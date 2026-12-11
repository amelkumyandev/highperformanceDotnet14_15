using System;
using System.Collections.Generic;

const int windowMs = 100;
const int serviceMs = 15;

Run("Completion-paced", fixedIntervalMs: null);
if (args is ["--fixed-15"])
    Run("Fixed arrivals", fixedIntervalMs: 15);
else
    Run("Fixed arrivals", fixedIntervalMs: 10);

static void Run(string name, int? fixedIntervalMs)
{
    var latencies = new List<int>();
    int nextArrival = 0;
    int workerFreeAt = 0;
    int completedByCutoff = 0;

    while (nextArrival < windowMs)
    {
        int startedAt = Math.Max(nextArrival, workerFreeAt);
        workerFreeAt = startedAt + serviceMs;
        latencies.Add(workerFreeAt - nextArrival);
        if (workerFreeAt <= windowMs)
            completedByCutoff++;

        nextArrival = fixedIntervalMs is int interval
            ? nextArrival + interval
            : workerFreeAt;
    }

    latencies.Sort();
    int p99Index = (int)Math.Ceiling(0.99 * latencies.Count) - 1;
    Console.WriteLine($"{name}: {latencies.Count} submitted, "
        + $"{completedByCutoff} complete by cutoff, "
        + $"p99 after drain = {latencies[p99Index]} ms");
}
