using System;

if (args is not ([] or ["--more-completions"]))
{
    Console.Error.WriteLine("Usage: OperatingBudget [--more-completions]");
    return 2;
}

const int windowSeconds = 10;
int durableInWindow = args.Length == 0 ? 7_950 : 8_050;
const int validOfferedInWindow = 8_000;
const int offeredDurableByDeadline = 7_920;
const decimal requiredGoodput = 800m;
const decimal requiredOnTimeFraction = 0.99m;
const decimal cpuCoreQuota = 2m;
const decimal usableCpuFraction = 0.70m;
const decimal observedCpuSeconds = 13.5m;

decimal goodput = (decimal)durableInWindow / windowSeconds;
decimal onTimeFraction = (decimal)offeredDurableByDeadline / validOfferedInWindow;
decimal cpuBudgetSeconds = cpuCoreQuota * usableCpuFraction * windowSeconds;
decimal targetCpuMsPerEvent = cpuBudgetSeconds * 1_000m
    / (requiredGoodput * windowSeconds);
decimal observedCpuMsPerEvent = observedCpuSeconds * 1_000m / durableInWindow;
string cpuOutcome = Outcome(observedCpuSeconds <= cpuBudgetSeconds);

Console.WriteLine(FormattableString.Invariant(
    $"Goodput: {goodput:0} events/s ({Outcome(goodput >= requiredGoodput)})"));
Console.WriteLine(FormattableString.Invariant(
    $"On time: {onTimeFraction:P2} ({Outcome(onTimeFraction >= requiredOnTimeFraction)})"));
Console.WriteLine(FormattableString.Invariant(
    $"CPU: {observedCpuSeconds:0.00}/{cpuBudgetSeconds:0.00} core-seconds ({cpuOutcome})"));
Console.WriteLine(FormattableString.Invariant(
    $"CPU per completion: {observedCpuMsPerEvent:0.00} ms (target: {targetCpuMsPerEvent:0.00} ms)"));

return 0;

static string Outcome(bool metTarget) => metTarget ? "met" : "missed";
