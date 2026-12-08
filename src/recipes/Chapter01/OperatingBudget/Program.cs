using System;

const int windowSeconds = 10;
const int durableCompletions = 7_950;
const int offeredEvents = 8_000;
const int eventsDurableByDeadline = 7_920;
const decimal requiredGoodput = 800m;
const decimal requiredOnTimeFraction = 0.99m;
const decimal cpuCoreQuota = 2m;
const decimal usableCpuFraction = 0.70m;
const decimal observedCpuSeconds = 13.5m;

decimal goodput = (decimal)durableCompletions / windowSeconds;
decimal onTimeFraction = (decimal)eventsDurableByDeadline / offeredEvents;
decimal cpuBudgetSeconds = cpuCoreQuota * usableCpuFraction * windowSeconds;
decimal targetCpuMsPerEvent = cpuBudgetSeconds * 1_000m
    / (requiredGoodput * windowSeconds);
decimal observedCpuMsPerEvent = observedCpuSeconds * 1_000m / durableCompletions;
string cpuOutcome = Outcome(observedCpuSeconds <= cpuBudgetSeconds);

Console.WriteLine(FormattableString.Invariant(
    $"Goodput: {goodput:0} events/s ({Outcome(goodput >= requiredGoodput)})"));
Console.WriteLine(FormattableString.Invariant(
    $"On time: {onTimeFraction:P2} ({Outcome(onTimeFraction >= requiredOnTimeFraction)})"));
Console.WriteLine(FormattableString.Invariant(
    $"CPU: {observedCpuSeconds:0.00}/{cpuBudgetSeconds:0.00} core-seconds ({cpuOutcome})"));
Console.WriteLine(FormattableString.Invariant(
    $"CPU per completion: {observedCpuMsPerEvent:0.00} ms (target: {targetCpuMsPerEvent:0.00} ms)"));

static string Outcome(bool metTarget) => metTarget ? "met" : "missed";
