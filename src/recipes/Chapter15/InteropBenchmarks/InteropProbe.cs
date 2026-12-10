using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

internal static class InteropProbe
{
    private const int Length = 4_096;
    private static uint[]? retainedPinned;
    private static NativeBuffer? retainedNative;

    internal static void HoldPinned()
    {
        var values = BoundaryBenchmarks.CreateValues(Length);
        GCHandle pin = GCHandle.Alloc(values, GCHandleType.Pinned);
        try
        {
            retainedPinned = values;
            uint checksum = SumPinned(pin, values.Length);
            Hold("pin", pin.AddrOfPinnedObject(), checksum);
        }
        finally
        {
            retainedPinned = null;
            pin.Free();
        }
    }

    internal static void HoldCopied()
    {
        using var owner = new NativeBuffer(Length);
        retainedNative = owner;
        try
        {
            uint checksum = FillNative(owner);
            Hold("copy", owner.DangerousGetHandle(), checksum);
        }
        finally
        {
            retainedNative = null;
        }
    }

    private static unsafe uint SumPinned(GCHandle pin, int length) =>
        NativeMethods.SumGenerated((uint*)pin.AddrOfPinnedObject(), (nuint)length);

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static uint FillNative(NativeBuffer owner) =>
        owner.CopyAndSum(BoundaryBenchmarks.CreateValues(Length));

    private static void Hold(string mode, nint address, uint checksum)
    {
        if (checksum != 0x984dc800u)
            throw new InvalidOperationException("The held checksum differs from the reference.");

        GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true, compacting: true);
        Console.WriteLine($"READY PID {Environment.ProcessId} {mode} address 0x{address:X} cells {Length} payload {Length * sizeof(uint)} checksum {checksum}.");
        Console.ReadLine();
        GC.KeepAlive(retainedPinned);
        GC.KeepAlive(retainedNative);
    }
}
