var report = new Report { Attempts = -1 };
Report? missing = null;
missing?.Attempts = ReadAttempts();
Console.WriteLine(report.Attempts);

static int ReadAttempts() => throw new InvalidOperationException();

sealed class Report
{
    public int Attempts { get; set => field = Math.Max(0, value); }
}
