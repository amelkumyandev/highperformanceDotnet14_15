using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.Json.Serialization;

return DeploymentWorker.Run();

internal static class DeploymentWorker
{
    private const int Expected = 528;
    private const int WarmupCount = 10_000;
    private const int MeasuredCount = 50_000;
    private static DeploymentItem[] latest = [];

    public static int Run()
    {
        Console.WriteLine("READY");
        if (Console.ReadLine() != "FIRST")
            return 2;

        int result = ProcessBatch();
        if (result != Expected)
            throw new InvalidDataException($"Unexpected first batch result: {result}.");
        Console.WriteLine($"FIRST {result}");

        switch (Console.ReadLine())
        {
            case "WARM":
                if (Repeat(WarmupCount) != (long)Expected * WarmupCount)
                    throw new InvalidDataException("The warm-up checksum differed.");
                long start = Stopwatch.GetTimestamp();
                long checksum = Repeat(MeasuredCount);
                double elapsedMs = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
                if (checksum != (long)Expected * MeasuredCount)
                    throw new InvalidDataException("The measured checksum differed.");
                Console.WriteLine(FormattableString.Invariant($"WARM {MeasuredCount} {checksum} {elapsedMs:F6}"));
                string? build = typeof(object).Assembly.GetCustomAttribute<AssemblyFileVersionAttribute>()?.Version;
                Console.WriteLine($"RUNTIME {RuntimeInformation.FrameworkDescription} build={build} {RuntimeInformation.ProcessArchitecture} dynamic-code={RuntimeFeature.IsDynamicCodeSupported}");
                break;
            case "HOLD":
                GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true);
                Console.WriteLine($"HEAP {latest.Length} items; PID {Environment.ProcessId}");
                break;
            default:
                return 2;
        }

        return Console.ReadLine() == "EXIT" ? 0 : 2;
    }

    private static long Repeat(int count)
    {
        long checksum = 0;
        for (int i = 0; i < count; i++)
            checksum += ProcessBatch();
        return checksum;
    }

    private static int ProcessBatch()
    {
        ReadOnlySpan<byte> input = """
          [{"Bytes":32,"Copies":2},{"Bytes":120,"Copies":3},
           {"Bytes":8,"Copies":5},{"Bytes":64,"Copies":1}]
          """u8;
        DeploymentItem[] items = JsonSerializer.Deserialize(input, BatchJsonContext.Default.DeploymentItemArray)
            ?? throw new InvalidDataException("Expected a JSON array.");

        int total = 0;
        foreach (DeploymentItem item in items)
            total += item.Bytes * item.Copies;
        latest = items;
        return total;
    }
}

internal readonly record struct DeploymentItem(int Bytes, int Copies);

[JsonSerializable(typeof(DeploymentItem[]))]
internal sealed partial class BatchJsonContext : JsonSerializerContext;
