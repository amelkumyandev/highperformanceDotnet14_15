using System.Diagnostics;
using System.Runtime;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;

internal static class LohCompaction
{
    private const int BufferCount = 384;
    private const int BufferBytes = 256 * 1024;
    private const int Survivors = BufferCount / 2;

    public static void Run(bool compactOnce)
    {
        var configuration = GC.GetConfigurationVariables();
        if (!OperatingSystem.IsWindows() || RuntimeInformation.ProcessArchitecture != Architecture.X64 ||
            RuntimeInformation.FrameworkDescription != ".NET 11.0.0" ||
            GCSettings.IsServerGC || Environment.ProcessorCount != 4 ||
            configuration["ConcurrentGC"] is not false ||
            Convert.ToInt64(configuration["GCDynamicAdaptationMode"]) != 0)
            throw new InvalidOperationException("Expected Windows x64, .NET 11.0.0, blocking Workstation GC, four visible processors and DATAS off.");

        GCSettings.LatencyMode = GCLatencyMode.Batch;
        var buffers = new byte[]?[BufferCount];
        var before = new ulong[Survivors];
        var after = new ulong[Survivors];
        for (int i = 0; i < buffers.Length; i++)
        {
            var buffer = new byte[BufferBytes];
            buffer.AsSpan().Fill((byte)(1 + i % 251));
            buffers[i] = buffer;
        }

        LabEvents.Log.Phase("LohSetup");
        GCSettings.LargeObjectHeapCompactionMode = GCLargeObjectHeapCompactionMode.Default;
        GC.Collect(2, GCCollectionMode.Forced, blocking: true, compacting: false);
        GCMemoryInfo setup = GC.GetGCMemoryInfo(GCKind.FullBlocking);
        if (setup.GenerationInfo[3].SizeAfterBytes < (long)BufferCount * BufferBytes)
            throw new InvalidOperationException("The setup did not place the requested payload on the LOH.");
        int totalBefore = GC.CollectionCount(0);
        for (int i = 0; i < Survivors; i++)
        {
            before[i] = PayloadAddress(buffers[2 * i + 1]!);
            buffers[2 * i] = null;
        }

        var policy = compactOnce ? GCLargeObjectHeapCompactionMode.CompactOnce : GCLargeObjectHeapCompactionMode.Default;
        GCSettings.LargeObjectHeapCompactionMode = policy;
        LabEvents.Log.Phase("LohCollectBegin");
        long start = Stopwatch.GetTimestamp();
        GC.Collect(2, GCCollectionMode.Forced, blocking: true, compacting: false);
        TimeSpan elapsed = Stopwatch.GetElapsedTime(start);
        LabEvents.Log.Phase("LohCollectEnd");

        GCMemoryInfo result = GC.GetGCMemoryInfo(GCKind.FullBlocking);
        var policyAfter = GCSettings.LargeObjectHeapCompactionMode;
        if (result.Index <= setup.Index || result.Generation != 2 || result.Concurrent ||
            GC.CollectionCount(0) - totalBefore != 1 || policyAfter != GCLargeObjectHeapCompactionMode.Default)
            throw new InvalidOperationException("The measured collection or the mode reset did not verify.");
        int moved = 0;
        long checksum = 0;
        for (int i = 0; i < Survivors; i++)
        {
            int slot = 2 * i + 1;
            byte[] buffer = buffers[slot]!;
            byte value = (byte)(1 + slot % 251);
            if (buffer.Length != BufferBytes || buffer.AsSpan().ContainsAnyExcept(value))
                throw new InvalidOperationException($"Survivor {slot} differed.");
            after[i] = PayloadAddress(buffer);
            if (before[i] != after[i])
                moved++;
            checksum += (long)value * buffer.Length;
        }
        if (GC.CollectionCount(0) - totalBefore != 1 || (compactOnce ? moved == 0 : moved != 0))
            throw new InvalidOperationException("Unexpected collection or LOH movement during verification.");

        GCGenerationInfo loh = result.GenerationInfo[3];
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            Policy = policy.ToString(),
            PolicyAfter = policyAfter.ToString(),
            Runtime = RuntimeInformation.FrameworkDescription,
            RuntimeBuild = FileVersionInfo.GetVersionInfo(typeof(object).Assembly.Location).FileVersion,
            Architecture = RuntimeInformation.ProcessArchitecture.ToString(),
            Processors = Environment.ProcessorCount,
            Server = GCSettings.IsServerGC,
            Latency = GCSettings.LatencyMode.ToString(),
            Configuration = configuration,
            BufferCount, BufferBytes, Survivors, Checksum = checksum,
            GcIndex = result.Index,
            CollectMs = elapsed.TotalMilliseconds,
            LohBeforeBytes = loh.SizeBeforeBytes,
            LohAfterBytes = loh.SizeAfterBytes,
            LohFragmentedBeforeBytes = loh.FragmentationBeforeBytes,
            LohFragmentedAfterBytes = loh.FragmentationAfterBytes,
            Moved = moved,
            Before = before,
            After = after
        }));
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static unsafe ulong PayloadAddress(byte[] buffer)
    {
        fixed (byte* payload = buffer)
            return (ulong)payload;
    }
}
