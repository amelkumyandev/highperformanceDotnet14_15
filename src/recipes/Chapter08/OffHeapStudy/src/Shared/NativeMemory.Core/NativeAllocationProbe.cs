using System.Security.Cryptography;

namespace ManagedVsOffHeap.NativeMemory;

public static unsafe class NativeAllocationProbe
{
    public static byte AllocateOnly(int size)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);
        void* pointer = System.Runtime.InteropServices.NativeMemory.Alloc((nuint)size);
        if (pointer is null)
        {
            throw new InsufficientMemoryException();
        }

        byte result = 0;
        System.Runtime.InteropServices.NativeMemory.Free(pointer);
        return result;
    }

    public static byte AllocateZeroed(int size)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);
        void* pointer = System.Runtime.InteropServices.NativeMemory.AllocZeroed((nuint)size);
        if (pointer is null)
        {
            throw new InsufficientMemoryException();
        }

        byte result = *(byte*)pointer;
        System.Runtime.InteropServices.NativeMemory.Free(pointer);
        return result;
    }

    public static byte AllocateAndTouchEveryPage(int size)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);
        void* pointer = System.Runtime.InteropServices.NativeMemory.Alloc((nuint)size);
        if (pointer is null)
        {
            throw new InsufficientMemoryException();
        }

        Span<byte> bytes = new(pointer, size);
        byte checksum = 0;
        for (int offset = 0; offset < size; offset += Environment.SystemPageSize)
        {
            bytes[offset] = 1;
            checksum ^= bytes[offset];
        }

        System.Runtime.InteropServices.NativeMemory.Free(pointer);
        return checksum;
    }

    public static byte AllocateAndFill(int size, byte value)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);
        void* pointer = System.Runtime.InteropServices.NativeMemory.Alloc((nuint)size);
        if (pointer is null)
        {
            throw new InsufficientMemoryException();
        }

        Span<byte> bytes = new(pointer, size);
        bytes.Fill(value);
        byte result = bytes[^1];
        CryptographicOperations.ZeroMemory(bytes);
        System.Runtime.InteropServices.NativeMemory.Free(pointer);
        return result;
    }
}
