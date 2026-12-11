using System.Diagnostics.Tracing;
using System.Runtime.InteropServices;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

if (!OperatingSystem.IsWindows() || RuntimeInformation.ProcessArchitecture != Architecture.X64)
{
    Console.Error.WriteLine("This sample uses the Windows x64 Universal C Runtime.");
    return 2;
}

if (args is ["--trace"])
    PinningProbe.Run(waitForDump: false);
else if (args is ["--hold"])
    PinningProbe.Run(waitForDump: true);
else if (args is ["--verify-pointer"])
    new PointerAccessBenchmarks().Verify();
else if (args is ["--verify"])
{
    foreach (int length in new[] { 4_096, 16_384 })
        new PinningBenchmarks { Length = length }.CheckResults();
    new PointerAccessBenchmarks().Verify();
    Console.WriteLine("Pinning and pointer access checks passed.");
}
else
    BenchmarkSwitcher.FromAssembly(typeof(PinningBenchmarks).Assembly).Run(args);

return 0;

[MemoryDiagnoser]
public class PinningBenchmarks
{
    private Chapter07Cell[] source = [];

    [Params(4_096, 16_384)]
    public int Length { get; set; }

    [GlobalSetup]
    public void CheckResults()
    {
        source = Payload.Create(Length);
        var different = (Chapter07Cell[])source.Clone();
        different[^1] = new Chapter07Cell((byte)(different[^1].Value ^ 1));

        if (ShortPin() != 0 || DirectPinnedAllocation() != 0 || Payload.Compare(source, different) == 0)
            throw new InvalidOperationException("The native comparator failed its positive and negative checks.");
    }

    [Benchmark(Baseline = true)]
    public int ShortPin() => FillAndCompare(new Chapter07Cell[Length]);

    [Benchmark]
    public int DirectPinnedAllocation() => FillAndCompare(GC.AllocateArray<Chapter07Cell>(Length, pinned: true));

    private int FillAndCompare(Chapter07Cell[] destination)
    {
        source.AsSpan().CopyTo(destination);
        return Payload.Compare(source, destination);
    }
}

[StructLayout(LayoutKind.Sequential)]
internal readonly record struct Chapter07Cell(byte Value);

internal static partial class Payload
{
    public static Chapter07Cell[] Create(int length)
    {
        var cells = new Chapter07Cell[length];
        for (int index = 0; index < cells.Length; index++)
            cells[index] = new Chapter07Cell((byte)(index % 251));
        return cells;
    }

    public static unsafe int Compare(Chapter07Cell[] first, Chapter07Cell[] second)
    {
        if (first.Length != second.Length)
            throw new ArgumentException("The compared buffers must have the same length.");

        fixed (Chapter07Cell* left = first)
        fixed (Chapter07Cell* right = second)
        {
            return Memcmp(left, right, (nuint)first.Length * (nuint)sizeof(Chapter07Cell));
        }
    }

    [LibraryImport("ucrtbase.dll", EntryPoint = "memcmp")]
    private static unsafe partial int Memcmp(void* left, void* right, nuint byteCount);
}

internal static class PinningProbe
{
    private static Chapter07Cell[] ordinary = [];
    private static Chapter07Cell[] pinned = [];
    private static Chapter07Cell[] belowThreshold = [];
    private static Chapter07Cell[] aboveThreshold = [];

    public static void Run(bool waitForDump)
    {
        ordinary = Payload.Create(4_096);
        pinned = GC.AllocateArray<Chapter07Cell>(ordinary.Length, pinned: true);
        ordinary.AsSpan().CopyTo(pinned);
        belowThreshold = new Chapter07Cell[84_000];
        aboveThreshold = new Chapter07Cell[86_000];
        if (Payload.Compare(ordinary, pinned) != 0)
            throw new InvalidOperationException("The diagnostic buffers differ.");

        GCHandle handle = GCHandle.Alloc(ordinary, GCHandleType.Pinned);
        try
        {
            PinningEvents.Log.Phase("BeforeCollection");
            GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true, compacting: true);
            PinningEvents.Log.Phase("AfterCollection");
            Console.WriteLine($"READY PID {Environment.ProcessId}; 4096 cells per matched pinning buffer.");
            if (waitForDump)
                Console.ReadLine();
        }
        finally
        {
            handle.Free();
            GC.KeepAlive(belowThreshold);
            GC.KeepAlive(aboveThreshold);
        }
    }
}

[EventSource(Name = "Chapter07-Pinning")]
internal sealed class PinningEvents : EventSource
{
    public static readonly PinningEvents Log = new();

    [Event(1, Level = EventLevel.Informational)]
    public void Phase(string name) => WriteEvent(1, name);
}
