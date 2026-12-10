using System.Runtime.InteropServices;

internal sealed unsafe class NativeBuffer : SafeHandle
{
    private readonly int length;

    internal NativeBuffer(int length) : base(IntPtr.Zero, ownsHandle: true)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(length);
        this.length = length;
        SetHandle((nint)NativeMemory.Alloc((nuint)length, (nuint)sizeof(uint)));
    }

    public override bool IsInvalid => handle == IntPtr.Zero;

    internal uint CopyAndSum(ReadOnlySpan<uint> source)
    {
        if (source.Length != length)
            throw new ArgumentException("The source length must match the native buffer.", nameof(source));

        bool lease = false;
        try
        {
            DangerousAddRef(ref lease);
            var destination = (uint*)DangerousGetHandle();
            source.CopyTo(new Span<uint>(destination, length));
            return NativeMethods.SumGenerated(destination, (nuint)length);
        }
        finally
        {
            if (lease)
                DangerousRelease();
        }
    }

    protected override bool ReleaseHandle()
    {
        NativeMemory.Free((void*)handle);
        return true;
    }
}
