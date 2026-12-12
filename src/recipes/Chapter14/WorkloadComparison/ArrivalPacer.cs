using System.Buffers.Binary;
using System.Diagnostics;
using System.IO.Pipes;

internal sealed class ArrivalPacer : IDisposable
{
    private readonly NamedPipeServerStream pipe;
    private readonly Process child;

    internal ArrivalPacer(long affinity)
    {
        string name = "hpnet-arrivals-" + Guid.NewGuid().ToString("N");
        pipe = new NamedPipeServerStream(name, PipeDirection.InOut, 1, PipeTransmissionMode.Byte,
            PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly, 65_536, 65_536);
        string host = Environment.ProcessPath ?? throw new InvalidOperationException("The .NET host path is unavailable.");
        var start = new ProcessStartInfo(host) { UseShellExecute = false };
        foreach (string arg in new[] { "exec", "--fx-version", "11.0.0", typeof(ArrivalPacer).Assembly.Location,
            "--pace", name, affinity.ToString(System.Globalization.CultureInfo.InvariantCulture) })
            start.ArgumentList.Add(arg);
        try
        {
            child = Process.Start(start) ?? throw new InvalidOperationException("Could not start the load generator.");
        }
        catch
        {
            pipe.Dispose();
            throw;
        }
    }

    internal int ProcessId => child.Id;

    internal async Task ConnectAsync()
    {
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        await pipe.WaitForConnectionAsync(deadline.Token);
    }

    internal async Task BeginAsync(long start, int rate, int count, CancellationToken token)
    {
        var request = new byte[16];
        BinaryPrimitives.WriteInt64LittleEndian(request, start);
        BinaryPrimitives.WriteInt32LittleEndian(request.AsSpan(8), rate);
        BinaryPrimitives.WriteInt32LittleEndian(request.AsSpan(12), count);
        await pipe.WriteAsync(request, token);
    }

    internal async ValueTask<long> ReadSentAsync(byte[] frame, CancellationToken token)
    {
        await pipe.ReadExactlyAsync(frame, token);
        return BinaryPrimitives.ReadInt64LittleEndian(frame);
    }

    internal static void Run(string name, long affinity)
    {
        if (!OperatingSystem.IsWindows())
            throw new PlatformNotSupportedException("The measured pacing fixture uses Windows processor affinity.");
        using var process = Process.GetCurrentProcess();
        process.ProcessorAffinity = new IntPtr(affinity);
        process.PriorityClass = ProcessPriorityClass.AboveNormal;
        using var pipe = new NamedPipeClientStream(".", name, PipeDirection.InOut);
        pipe.Connect(15_000);
        using var reader = new BinaryReader(pipe);
        using var writer = new BinaryWriter(pipe);
        while (true)
        {
            long start;
            try { start = reader.ReadInt64(); }
            catch (EndOfStreamException) { return; }
            int rate = reader.ReadInt32();
            int count = reader.ReadInt32();
            if (rate is < 1 or > 1_000 || count is < 1 or > 10_000)
                throw new InvalidDataException("Invalid pacing request.");
            for (int i = 0; i < count; i++)
            {
                WaitUntil(DueAt(start, i, rate));
                writer.Write(Stopwatch.GetTimestamp());
            }
        }
    }

    internal static long DueAt(long start, int arrival, int rate) => start + arrival * Stopwatch.Frequency / rate;

    private static void WaitUntil(long due)
    {
        TimeSpan remaining;
        while ((remaining = Stopwatch.GetElapsedTime(Stopwatch.GetTimestamp(), due)) > TimeSpan.Zero)
        {
            if (remaining.TotalMilliseconds > 20)
                Thread.Sleep(1);
            else
                Thread.SpinWait(32);
        }
    }

    public void Dispose()
    {
        pipe.Dispose();
        if (!child.WaitForExit(5_000))
        {
            child.Kill();
            child.WaitForExit();
        }
        child.Dispose();
    }
}
