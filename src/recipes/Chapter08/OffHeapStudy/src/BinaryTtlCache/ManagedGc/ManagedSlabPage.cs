using System.Security.Cryptography;
using ManagedVsOffHeap.Storage;

namespace ManagedVsOffHeap.BinaryTtlCache.Managed;

internal sealed class ManagedSlabPage
{
    private byte[] _buffer;
    private readonly ulong[] _generations;
    private readonly ulong[] _keys;
    private readonly bool[] _occupied;
    private readonly int[] _freeSlots;
    private int _freeSlotCount;

    public ManagedSlabPage(long pageId, int capacity, int slotSize)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(capacity);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(slotSize);

        int slotCount = capacity / slotSize;
        if (slotCount == 0)
        {
            throw new ArgumentException("The page must contain at least one complete slot.", nameof(capacity));
        }

        PageId = pageId;
        Capacity = capacity;
        SlotSize = slotSize;
        SlotCount = slotCount;
        State = PageState.Free;

        _buffer = new byte[capacity];
        _generations = new ulong[slotCount];
        _keys = new ulong[slotCount];
        _occupied = new bool[slotCount];
        _freeSlots = new int[slotCount];
        _freeSlotCount = slotCount;

        // Popping from the end makes first use progress from the lowest offset.
        for (int slotIndex = 0; slotIndex < slotCount; slotIndex++)
        {
            _freeSlots[slotIndex] = slotCount - slotIndex - 1;
        }
    }

    public long PageId { get; }

    public int Capacity { get; }

    public int SlotSize { get; }

    public int SlotCount { get; }

    public int OccupiedCount { get; private set; }

    public PageState State { get; private set; }

    public bool IsAllocationQueued { get; set; }

    public ManagedSlabPage? NextAvailablePage { get; set; }

    public bool HasReusableSlots => _freeSlotCount != 0 && State is PageState.Free or PageState.Active;

    public bool IsPermanentlyExhausted => OccupiedCount == 0 && _freeSlotCount == 0;

    public bool TryAllocate(ulong key, int valueLength, out RecordHandle handle)
    {
        if ((uint)valueLength > (uint)SlotSize || State is PageState.Disposed or PageState.Retiring)
        {
            handle = default;
            return false;
        }

        while (_freeSlotCount != 0)
        {
            int slotIndex = _freeSlots[--_freeSlotCount];
            ulong currentGeneration = _generations[slotIndex];

            // A wrapped generation must never make an old handle valid again. The
            // affected slot is permanently removed from this page's free list.
            if (currentGeneration == ulong.MaxValue)
            {
                continue;
            }

            ulong generation = currentGeneration == 0
                ? StorageDefaults.InitialGeneration
                : StorageValidation.NextGeneration(currentGeneration);
            int offset = checked(slotIndex * SlotSize);

            _generations[slotIndex] = generation;
            _keys[slotIndex] = key;
            _occupied[slotIndex] = true;
            OccupiedCount++;
            State = PageState.Active;
            handle = new RecordHandle(PageId, checked((uint)offset), checked((uint)valueLength), generation);
            return true;
        }

        handle = default;
        return false;
    }

    public bool TryGetValue(
        RecordHandle handle,
        ulong key,
        out ReadOnlySpan<byte> value,
        out bool generationMismatch,
        out bool boundsRejected)
    {
        value = default;
        generationMismatch = false;
        boundsRejected = false;

        if (State != PageState.Active || handle.PageId != PageId)
        {
            boundsRejected = true;
            return false;
        }

        if (handle.Offset % (uint)SlotSize != 0 ||
            handle.Length > (uint)SlotSize ||
            !StorageValidation.IsRangeValid(handle.Offset, handle.Length, (nuint)Capacity))
        {
            boundsRejected = true;
            return false;
        }

        uint slotNumber = handle.Offset / (uint)SlotSize;
        if (slotNumber >= (uint)SlotCount)
        {
            boundsRejected = true;
            return false;
        }

        int slotIndex = checked((int)slotNumber);
        if (_generations[slotIndex] != handle.Generation)
        {
            generationMismatch = true;
            return false;
        }

        if (!_occupied[slotIndex] || _keys[slotIndex] != key)
        {
            boundsRejected = true;
            return false;
        }

        value = _buffer.AsSpan(checked((int)handle.Offset), checked((int)handle.Length));
        return true;
    }

    public void Write(in RecordHandle handle, ReadOnlySpan<byte> value)
    {
        int slotIndex = GetValidatedSlotIndex(handle);
        if (!_occupied[slotIndex] || _generations[slotIndex] != handle.Generation)
        {
            throw new InvalidOperationException("The destination slot is not active for this handle generation.");
        }

        value.CopyTo(_buffer.AsSpan(checked((int)handle.Offset), value.Length));
    }

    public bool Release(in RecordHandle handle, ulong key, bool zeroOnRelease)
    {
        if (!TryGetSlotIndex(handle, out int slotIndex) ||
            !_occupied[slotIndex] ||
            _keys[slotIndex] != key ||
            _generations[slotIndex] != handle.Generation)
        {
            return false;
        }

        if (zeroOnRelease)
        {
            CryptographicOperations.ZeroMemory(
                _buffer.AsSpan(checked(slotIndex * SlotSize), SlotSize));
        }

        _occupied[slotIndex] = false;
        _keys[slotIndex] = 0;
        _freeSlots[_freeSlotCount++] = slotIndex;
        OccupiedCount--;
        State = OccupiedCount == 0 ? PageState.Free : PageState.Active;
        return true;
    }

    public void DisposePage(bool zeroOnRelease)
    {
        if (State == PageState.Disposed)
        {
            return;
        }

        State = PageState.Retiring;
        if (zeroOnRelease)
        {
            CryptographicOperations.ZeroMemory(_buffer.AsSpan());
        }

        _buffer = [];
        IsAllocationQueued = false;
        NextAvailablePage = null;
        State = PageState.Disposed;
    }

    private int GetValidatedSlotIndex(in RecordHandle handle)
    {
        if (!TryGetSlotIndex(handle, out int slotIndex))
        {
            throw new InvalidOperationException("The handle does not identify a valid slot in this page.");
        }

        return slotIndex;
    }

    private bool TryGetSlotIndex(in RecordHandle handle, out int slotIndex)
    {
        slotIndex = 0;
        if (handle.PageId != PageId ||
            handle.Offset % (uint)SlotSize != 0 ||
            handle.Length > (uint)SlotSize ||
            !StorageValidation.IsRangeValid(handle.Offset, handle.Length, (nuint)Capacity))
        {
            return false;
        }

        uint slotNumber = handle.Offset / (uint)SlotSize;
        if (slotNumber >= (uint)SlotCount)
        {
            return false;
        }

        slotIndex = checked((int)slotNumber);
        return true;
    }
}
