using System.Diagnostics;

internal static class PrefixPairs
{
    private const int Count = 8192;

    internal static void Run()
    {
        var test = new PrefixCostBenchmarks();
        test.Setup();
        Func<long> a = test.BufferAll, b = test.BufferPrefix;
        for (int i = 0; i < 4; i++)
        {
            Measure(a);
            Measure(b);
        }
        Console.WriteLine("Pair,First,BufferAll_ns,BufferPrefix_ns");
        for (int pair = 1; pair <= 12; pair++)
        {
            bool ab = pair % 2 == 1;
            double first = Measure(ab ? a : b);
            double second = Measure(ab ? b : a);
            double all = ab ? first : second;
            double prefix = ab ? second : first;
            string order = ab ? "BufferAll" : "BufferPrefix";
            Console.WriteLine(FormattableString.Invariant(
                $"{pair},{order},{all:F3},{prefix:F3}"));
        }
    }

    private static double Measure(Func<long> operation)
    {
        long sum = 0;
        long start = Stopwatch.GetTimestamp();
        for (int i = 0; i < Count; i++)
            sum += operation();
        long ticks = Stopwatch.GetTimestamp() - start;
        if (sum != Count * 1024L * (11 + 12 * 1023 / 2))
            throw new InvalidOperationException("Incorrect sum.");
        return ticks * 1e9 / Stopwatch.Frequency / Count;
    }
}
