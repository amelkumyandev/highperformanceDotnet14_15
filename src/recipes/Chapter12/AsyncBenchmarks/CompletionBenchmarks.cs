using BenchmarkDotNet.Attributes;

public enum CompletionPath { Completed, Suspended }

[MemoryDiagnoser]
public class CompletionBenchmarks
{
    [Params(CompletionPath.Completed, CompletionPath.Suspended)]
    public CompletionPath Path { get; set; }

    [GlobalSetup]
    public void Check()
    {
        if (TaskResult().GetAwaiter().GetResult() != AsyncOperations.Expected ||
            ValueTaskResult().GetAwaiter().GetResult() != AsyncOperations.Expected)
            throw new InvalidOperationException("Both operations must return the same result.");
    }

    [Benchmark(Baseline = true)]
    public Task<int> TaskResult()
    {
        if (Path == CompletionPath.Completed)
            return AsyncOperations.ReadTask(AsyncOperations.CompletedInput);

        var gate = AsyncOperations.NewGate();
        Task<int> result = AsyncOperations.ReadTask(gate.Task);
        gate.SetResult(AsyncOperations.Input);
        return result;
    }

    [Benchmark]
    public ValueTask<int> ValueTaskResult()
    {
        if (Path == CompletionPath.Completed)
            return AsyncOperations.ReadValueTask(AsyncOperations.CompletedInput);

        var gate = AsyncOperations.NewGate();
        ValueTask<int> result = AsyncOperations.ReadValueTask(gate.Task);
        gate.SetResult(AsyncOperations.Input);
        return result;
    }
}
