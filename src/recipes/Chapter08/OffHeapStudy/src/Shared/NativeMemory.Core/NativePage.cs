using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using ManagedVsOffHeap.Storage;

namespace ManagedVsOffHeap.NativeMemory;

public delegate void NativeSpanReader<TState>(ReadOnlySpan<byte> value, TState state);

public sealed unsafe class NativePage : IDisposable
{
    private readonly object _gate = new();
    private readonly NativeBufferHandle _buffer;
    private readonly NativeMemoryLedger _ledger;
    private readonly TimeSpan _disposalTimeout;
    private int _activeReaders;
    private bool _disposing;
    private bool _disposed;

    public NativePage(
        long pageId,
        int capacity,
        NativeMemoryLedger ledger,
        int alignment = 0,
        bool testMode = false,
        bool zeroOnRelease = false,
        TimeSpan? disposalTimeout = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(capacity);
        ArgumentNullException.ThrowIfNull(ledger);

        PageId = pageId;
        Capacity = capacity;
        _ledger = ledger;
        _disposalTimeout = disposalTimeout ?? StorageDefaults.DisposalTimeout;
        _buffer = new NativeBufferHandle((nuint)capacity, (nuint)alignment, ledger, testMode, zeroOnRelease);
        Generation = StorageDefaults.InitialGeneration;
        State = PageState.Active;
    }

    public long PageId { get; }

    public int Capacity { get; }

    public ulong Generation { get; private set; }

    public PageState State { get; private set; }

    public int ActiveReaders => Volatile.Read(ref _activeReaders);

    public RecordHandle CreateHandle(uint offset, uint length)
    {
        lock (_gate)
        {
            ThrowIfDisposed();
            if (State != PageState.Active)
            {
                throw new InvalidOperationException("Handles can only be created for active pages.");
            }

            ValidateRange(offset, length);
            return new RecordHandle(PageId, offset, length, Generation);
        }
    }

    public void WriteBytes(uint offset, ReadOnlySpan<byte> value)
    {
        lock (_gate)
        {
            ThrowIfDisposed();
            if (State != PageState.Active)
            {
                throw new InvalidOperationException("Cannot write a non-active page.");
            }

            ValidateRange(offset, checked((uint)value.Length));
            value.CopyTo(new Span<byte>(_buffer.DataPointer + offset, value.Length));
        }
    }

    public void Fill(uint offset, uint length, byte value)
    {
        lock (_gate)
        {
            ThrowIfDisposed();
            if (State != PageState.Active)
            {
                throw new InvalidOperationException("Cannot fill a non-active page.");
            }

            ValidateRange(offset, length);
            Span<byte> destination = new(_buffer.DataPointer + offset, checked((int)length));
            if (value == 0)
            {
                CryptographicOperations.ZeroMemory(destination);
            }
            else
            {
                destination.Fill(value);
            }
        }
    }

    public void WriteUnmanaged<T>(uint offset, in T value)
        where T : unmanaged
    {
        uint length = checked((uint)Unsafe.SizeOf<T>());
        lock (_gate)
        {
            ThrowIfDisposed();
            if (State != PageState.Active)
            {
                throw new InvalidOperationException("Cannot write a non-active page.");
            }

            ValidateRange(offset, length);
            Unsafe.WriteUnaligned(_buffer.DataPointer + offset, value);
        }
    }

    public bool TryReadUnmanaged<T>(RecordHandle handle, out T value)
        where T : unmanaged
    {
        int expectedLength = Unsafe.SizeOf<T>();
        if (handle.Length != expectedLength || !TryAcquire(handle, out NativePageLease? lease))
        {
            value = default;
            return false;
        }

        using (lease)
        {
            value = Unsafe.ReadUnaligned<T>(_buffer.DataPointer + handle.Offset);
            return true;
        }
    }

    public bool TryReadBytes<TState>(
        RecordHandle handle,
        TState state,
        NativeSpanReader<TState> reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        if (!TryAcquire(handle, out NativePageLease? lease))
        {
            return false;
        }

        using (lease)
        {
            reader(new ReadOnlySpan<byte>(_buffer.DataPointer + handle.Offset, checked((int)handle.Length)), state);
            return true;
        }
    }

    public bool TryAcquire(RecordHandle handle, out NativePageLease? lease)
    {
        lock (_gate)
        {
            if (_disposed || _disposing || State != PageState.Active || handle.PageId != PageId)
            {
                lease = null;
                return false;
            }

            if (handle.Generation == 0 || handle.Generation != Generation)
            {
                _ledger.RecordGenerationMismatch();
                lease = null;
                return false;
            }

            if (!StorageValidation.IsRangeValid(handle.Offset, handle.Length, (nuint)Capacity))
            {
                _ledger.RecordBoundsRejection();
                lease = null;
                return false;
            }

            _activeReaders++;
            _ledger.ReaderEntered();
            lease = new NativePageLease(this);
            return true;
        }
    }

    public void Retire()
    {
        lock (_gate)
        {
            ThrowIfDisposed();
            if (State != PageState.Active)
            {
                return;
            }

            State = PageState.Retiring;
            _ledger.PageRetired(Capacity);
            if (_activeReaders == 0)
            {
                State = PageState.Reclaimable;
            }
        }
    }

    public bool TryReclaim()
    {
        lock (_gate)
        {
            ThrowIfDisposed();
            if (State == PageState.Retiring && _activeReaders == 0)
            {
                State = PageState.Reclaimable;
            }

            if (State != PageState.Reclaimable)
            {
                return false;
            }

            State = PageState.Free;
            Generation = StorageValidation.NextGeneration(Generation);
            _ledger.PageReclaimed(Capacity);
            return true;
        }
    }

    public void Reactivate()
    {
        lock (_gate)
        {
            ThrowIfDisposed();
            if (State != PageState.Free)
            {
                throw new InvalidOperationException("Only a reclaimed page can be reactivated.");
            }

            State = PageState.Active;
        }
    }

    public bool TestGuards() => _buffer.GuardsAreValid();

    public void Dispose()
    {
        PageState priorState;
        lock (_gate)
        {
            if (_disposed)
            {
                return;
            }

            if (_disposing)
            {
                throw new InvalidOperationException($"Page {PageId} disposal is already in progress.");
            }

            _disposing = true;
            priorState = State;
            State = PageState.Disposed;
            long deadline = Stopwatch.GetTimestamp() + (long)(_disposalTimeout.TotalSeconds * Stopwatch.Frequency);
            while (_activeReaders != 0)
            {
                TimeSpan remaining = TimeSpan.FromSeconds((double)(deadline - Stopwatch.GetTimestamp()) / Stopwatch.Frequency);
                if (remaining <= TimeSpan.Zero || !Monitor.Wait(_gate, remaining))
                {
                    _disposing = false;
                    State = priorState;
                    Monitor.PulseAll(_gate);
                    throw new TimeoutException($"Page {PageId} still has {_activeReaders} active reader(s).");
                }
            }

            _disposed = true;
            _disposing = false;
            State = PageState.Disposed;
        }

        _buffer.Dispose();
    }

    internal void ReleaseReader()
    {
        lock (_gate)
        {
            if (_activeReaders <= 0)
            {
                throw new InvalidOperationException("Reader count underflow.");
            }

            _activeReaders--;
            _ledger.ReaderExited();
            if (_activeReaders == 0)
            {
                if (State == PageState.Retiring)
                {
                    State = PageState.Reclaimable;
                }

                Monitor.PulseAll(_gate);
            }
        }
    }

    private void ValidateRange(uint offset, uint length)
    {
        if (!StorageValidation.IsRangeValid(offset, length, (nuint)Capacity))
        {
            _ledger.RecordBoundsRejection();
            throw new ArgumentOutOfRangeException(nameof(offset), "The requested range is outside the page.");
        }
    }

    private void ThrowIfDisposed() => ObjectDisposedException.ThrowIf(_disposed || _disposing, this);
}

public sealed class NativePageLease : IDisposable
{
    private NativePage? _page;

    internal NativePageLease(NativePage page) => _page = page;

    public void Dispose() => Interlocked.Exchange(ref _page, null)?.ReleaseReader();
}
