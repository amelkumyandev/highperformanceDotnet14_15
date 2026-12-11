using System.Security.Cryptography;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace ManagedVsOffHeap.NativeMemory;

internal sealed unsafe class NativeBufferHandle : SafeHandleZeroOrMinusOneIsInvalid
{
    private const int GuardBytes = 64;
    private const byte GuardPattern = 0xA5;
    private readonly nuint _allocatedBytes;
    private readonly nuint _logicalBytes;
    private readonly nuint _dataOffset;
    private readonly bool _aligned;
    private readonly bool _testMode;
    private readonly bool _zeroOnRelease;
    private readonly NativeMemoryLedger _ledger;

    internal NativeBufferHandle(
        nuint logicalBytes,
        nuint alignment,
        NativeMemoryLedger ledger,
        bool testMode,
        bool zeroOnRelease)
        : base(ownsHandle: true)
    {
        ArgumentOutOfRangeException.ThrowIfZero(logicalBytes);
        ArgumentNullException.ThrowIfNull(ledger);

        _logicalBytes = logicalBytes;
        _ledger = ledger;
        _testMode = testMode;
        _zeroOnRelease = zeroOnRelease;
        _dataOffset = testMode ? (nuint)GuardBytes : 0;
        nuint requested = checked(logicalBytes + (testMode ? (nuint)(GuardBytes * 2) : 0));
        _aligned = alignment != 0;
        _allocatedBytes = _aligned ? RoundUp(requested, alignment) : requested;

        void* pointer = _aligned
            ? System.Runtime.InteropServices.NativeMemory.AlignedAlloc(_allocatedBytes, alignment)
            : System.Runtime.InteropServices.NativeMemory.Alloc(_allocatedBytes);
        if (pointer is null)
        {
            ledger.AllocationFailed();
            throw new InsufficientMemoryException($"Unable to allocate {_allocatedBytes} native bytes.");
        }

        SetHandle((nint)pointer);
        ledger.AllocationSucceeded(checked((long)_allocatedBytes));
        InitializePatterns();
    }

    internal nuint LogicalBytes => _logicalBytes;

    internal byte* DataPointer
    {
        get
        {
            ObjectDisposedException.ThrowIf(IsClosed || IsInvalid, this);
            return (byte*)handle + _dataOffset;
        }
    }

    internal bool GuardsAreValid()
    {
        if (!_testMode || IsClosed || IsInvalid)
        {
            return true;
        }

        ReadOnlySpan<byte> leading = new((void*)handle, GuardBytes);
        ReadOnlySpan<byte> trailing = new((byte*)handle + _dataOffset + _logicalBytes, GuardBytes);
        return AllEqual(leading, GuardPattern) && AllEqual(trailing, GuardPattern);
    }

    protected override bool ReleaseHandle()
    {
        if (handle == IntPtr.Zero)
        {
            return true;
        }

        byte* data = (byte*)handle + _dataOffset;
        Span<byte> payload = new(data, checked((int)_logicalBytes));
        if (_zeroOnRelease)
        {
            CryptographicOperations.ZeroMemory(payload);
        }
        else if (_testMode)
        {
            payload.Fill(0xDD);
        }
        if (_aligned)
        {
            System.Runtime.InteropServices.NativeMemory.AlignedFree((void*)handle);
        }
        else
        {
            System.Runtime.InteropServices.NativeMemory.Free((void*)handle);
        }

        _ledger.Freed(checked((long)_allocatedBytes));
        handle = IntPtr.Zero;
        return true;
    }

    private static nuint RoundUp(nuint value, nuint alignment)
    {
        if (alignment == 0 || (alignment & (alignment - 1)) != 0)
        {
            throw new ArgumentOutOfRangeException(nameof(alignment), "Alignment must be a power of two.");
        }

        return checked((value + alignment - 1) & ~(alignment - 1));
    }

    private void InitializePatterns()
    {
        if (_testMode)
        {
            new Span<byte>((void*)handle, GuardBytes).Fill(GuardPattern);
            new Span<byte>((byte*)handle + _dataOffset + _logicalBytes, GuardBytes).Fill(GuardPattern);
        }

        new Span<byte>(DataPointer, checked((int)_logicalBytes)).Fill(0xCD);
    }

    private static bool AllEqual(ReadOnlySpan<byte> bytes, byte expected)
    {
        foreach (byte value in bytes)
        {
            if (value != expected)
            {
                return false;
            }
        }

        return true;
    }
}
