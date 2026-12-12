using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Running;

namespace CoreClrLab;

public static class Program
{
    public static void Main(string[] args)
    {
        switch (args)
        {
            case ["--verify"]:
                ReportRuntime();
                foreach (ReceiverMix mix in Enum.GetValues<ReceiverMix>())
                {
                    DispatchBenchmarks.Verify(mix);
                    Console.WriteLine($"{mix}: {DispatchBenchmarks.ExpectedChecksum}");
                }
                break;
            case ["--inspect", "Mono"]:
                Inspect(ReceiverMix.Mono);
                break;
            case ["--inspect", "Mixed"]:
                Inspect(ReceiverMix.Mixed);
                break;
            case ["--hold"]:
                ReportRuntime();
                HeapProbe.Hold();
                break;
            default:
                BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args, BenchmarkConfiguration());
                break;
        }
    }

    private static ManualConfig BenchmarkConfiguration()
    {
        var common = Job.Default

            .WithLaunchCount(3)
            .WithWarmupCount(4)
            .WithIterationCount(10)
            .WithIterationTime(Perfolizer.Horology.TimeInterval.FromMilliseconds(100))
            .WithEnvironmentVariable("DOTNET_TieredCompilation", "1")
            .WithEnvironmentVariable("DOTNET_TC_QuickJit", "1")
            .WithEnvironmentVariable("DOTNET_TC_QuickJitForLoops", "1")
            .WithEnvironmentVariable("DOTNET_ReadyToRun", "0");

        return ManualConfig.Create(DefaultConfig.Instance)
            .AddJob(common.WithId("PgoOff").WithEnvironmentVariable("DOTNET_TieredPGO", "0").AsBaseline())
            .AddJob(common.WithId("PgoOn").WithEnvironmentVariable("DOTNET_TieredPGO", "1"))
            .AddExporter(BenchmarkDotNet.Exporters.Csv.CsvMeasurementsExporter.Default);
    }

    private static void Inspect(ReceiverMix mix)
    {
        ReportRuntime();
        DispatchBenchmarks.Verify(mix);
        IScore[] receivers = DispatchBenchmarks.CreateReceivers(mix);
        long checksum = 0;
        for (int phase = 0; phase < 40; phase++)
        {
            for (int call = 0; call < 1_000; call++)
                checksum += DispatchKernel.Sum(receivers);

            Thread.Sleep(20);
        }

        long expected = 40_000L * DispatchBenchmarks.ExpectedChecksum;
        if (checksum != expected)
            throw new InvalidOperationException($"Expected {expected}, got {checksum}.");

        Console.WriteLine(FormattableString.Invariant(
            $"Inspect {mix}: {checksum}; DOTNET_TieredPGO={Environment.GetEnvironmentVariable("DOTNET_TieredPGO")}"));
    }

    private static void ReportRuntime() =>
        Console.WriteLine(FormattableString.Invariant(
            $"{RuntimeInformation.FrameworkDescription}; build {FileVersionInfoForRuntime()}; {RuntimeInformation.ProcessArchitecture}"));

    private static string FileVersionInfoForRuntime()
    {
        string runtime = Path.GetDirectoryName(typeof(object).Assembly.Location)!;
        string file = OperatingSystem.IsWindows() ? "coreclr.dll" :
            OperatingSystem.IsMacOS() ? "libcoreclr.dylib" : "libcoreclr.so";
        return System.Diagnostics.FileVersionInfo.GetVersionInfo(Path.Combine(runtime, file)).FileVersion ??
            Environment.Version.ToString();
    }
}

public enum ReceiverMix { Mono, Mixed }

public interface IScore
{
    int Apply(int value);
}

public sealed class AddBias : IScore
{
    public int Apply(int value) => value + 3;
}

public sealed class SubtractNegativeBias : IScore
{
    public int Apply(int value) => value - (-3);
}

public static class DispatchKernel
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int Sum(IScore[] receivers)
    {
        int sum = 0;
        for (int i = 0; i < receivers.Length; i++)
            sum += receivers[i].Apply(i);

        return sum;
    }
}

[MemoryDiagnoser]
public class DispatchBenchmarks
{
    private const int Count = 1_024;
    public const int ExpectedChecksum = Count * (Count - 1) / 2 + Count * 3;
    private IScore[] receivers = null!;

    [Params(ReceiverMix.Mono, ReceiverMix.Mixed)]
    public ReceiverMix Mix { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        receivers = CreateReceivers(Mix);
        Verify(Mix, receivers);
    }

    [Benchmark]
    public int DispatchBatch() => DispatchKernel.Sum(receivers);

    public static IScore[] CreateReceivers(ReceiverMix mix)
    {
        IScore add = new AddBias();
        IScore subtract = new SubtractNegativeBias();
        var result = new IScore[Count];
        for (int i = 0; i < result.Length; i++)
            result[i] = mix == ReceiverMix.Mixed && (i & 1) != 0 ? subtract : add;

        return result;
    }

    public static void Verify(ReceiverMix mix) => Verify(mix, CreateReceivers(mix));

    private static void Verify(ReceiverMix mix, IScore[] fixture)
    {
        int result = DispatchKernel.Sum(fixture);
        if (result != ExpectedChecksum)
            throw new InvalidOperationException($"{mix} expected {ExpectedChecksum}, got {result}.");
    }
}

public sealed class BufferOwner
{
    public byte[] Buffer { get; } = new byte[4_096];
}

public static class HeapProbe
{
    private const int Count = 512;
    private static BufferOwner[]? owners;

    public static void Hold()
    {
        long byteCount = Populate();
        Console.WriteLine(string.Create(
            CultureInfo.InvariantCulture, $"PID {Environment.ProcessId}; owners {Count}; payload bytes {byteCount}"));
        Console.WriteLine("Press Enter to clear the root and collect.");
        if (Console.ReadLine() is null)
            return;

        owners = null;
        GC.Collect(2, GCCollectionMode.Forced, blocking: true, compacting: false);
        Console.WriteLine("Root cleared and Gen 2 collected. Press Enter to exit.");
        Console.ReadLine();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static long Populate()
    {
        var fixture = new BufferOwner[Count];
        long byteCount = 0;
        for (int i = 0; i < fixture.Length; i++)
        {
            var owner = new BufferOwner();
            owner.Buffer[0] = (byte)i;
            fixture[i] = owner;
            byteCount += owner.Buffer.Length;
        }

        owners = fixture;
        return byteCount;
    }
}
