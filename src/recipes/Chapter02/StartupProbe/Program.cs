using System.Diagnostics;

const int readingCount = 1_024;
const int expected = 523_776;
const int launchCount = 5;
const int warmupCalls = 10_000;
const int measuredCalls = 50_000;

if (args is ["--child"])
{
    Console.WriteLine(Sum(CreateFixture()) == expected ? "READY" : "INVALID");
    return;
}

Console.WriteLine(System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription);
Console.WriteLine($"Parent PID: {Environment.ProcessId}");
for (int launch = 1; launch <= launchCount; launch++)
{
    TimeSpan readiness = await MeasureReadinessAsync();
    Console.WriteLine(FormattableString.Invariant(
        $"Fresh process {launch}: {readiness.TotalMilliseconds:F3} ms"));
}

int[] readings = CreateFixture();
if (VerifyRepeatedSum(readings, warmupCalls) != (long)expected * warmupCalls)
    throw new InvalidOperationException("The warm-up result was incorrect.");

long start = Stopwatch.GetTimestamp();
long checksum = VerifyRepeatedSum(readings, measuredCalls);
TimeSpan elapsed = Stopwatch.GetElapsedTime(start);
if (checksum != (long)expected * measuredCalls)
    throw new InvalidOperationException("The measured result was incorrect.");

Console.WriteLine(FormattableString.Invariant(
    $"Warm batch: {measuredCalls} calls in {elapsed.TotalMilliseconds:F3} ms"));
Console.WriteLine(FormattableString.Invariant(
    $"Average per warm call: {elapsed.TotalMicroseconds / measuredCalls:F3} us"));

static async Task<TimeSpan> MeasureReadinessAsync()
{
    string executable = Environment.ProcessPath
        ?? throw new InvalidOperationException("Cannot locate the executable.");
    var command = new ProcessStartInfo(executable)
    {
        UseShellExecute = false,
        RedirectStandardOutput = true
    };
    if (Path.GetFileNameWithoutExtension(executable)
        .Equals("dotnet", StringComparison.OrdinalIgnoreCase))
    {
        command.ArgumentList.Add(typeof(Program).Assembly.Location);
    }

    command.ArgumentList.Add("--child");
    long start = Stopwatch.GetTimestamp();
    using Process child = Process.Start(command)
        ?? throw new InvalidOperationException("Could not start the child process.");
    using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
    try
    {
        string? marker = await child.StandardOutput.ReadLineAsync(timeout.Token);
        TimeSpan elapsed = Stopwatch.GetElapsedTime(start);
        await child.WaitForExitAsync(timeout.Token);
        if (marker != "READY" || child.ExitCode != 0)
            throw new InvalidOperationException("The child did not report readiness.");

        return elapsed;
    }
    finally
    {
        try
        {
            if (!child.HasExited)
                child.Kill();
        }
        catch (InvalidOperationException) when (child.HasExited)
        {
            // The child exited between the status check and Kill.
        }
    }
}

static int[] CreateFixture()
{
    var data = new int[readingCount];
    for (int index = 0; index < data.Length; index++)
        data[index] = index;

    return data;
}

static long VerifyRepeatedSum(int[] data, int count)
{
    long total = 0;
    for (int iteration = 0; iteration < count; iteration++)
        total += Sum(data);

    return total;
}

static int Sum(int[] data)
{
    int total = 0;
    foreach (int reading in data)
        total += reading;

    return total;
}
