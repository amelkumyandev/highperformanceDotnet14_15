using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;

internal static class AsyncOperations
{
    internal const int Input = 123;
    internal const int Expected = Input + 1;
    internal static readonly Task<int> CompletedInput = Task.FromResult(Input);

    internal static TaskCompletionSource<int> NewGate() =>
        new(TaskCreationOptions.RunContinuationsAsynchronously);

    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static async Task<int> ReadTask(Task<int> source)
    {
        int value = await source.ConfigureAwait(false);
        return value + 1;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static async ValueTask<int> ReadValueTask(Task<int> source)
    {
        int value = await source.ConfigureAwait(false);
        return value + 1;
    }

    internal static async Task Verify()
    {
        Task<int> inline = ReadTask(CompletedInput);
        ValueTask<int> inlineValue = ReadValueTask(CompletedInput);
        if (!inline.IsCompletedSuccessfully || !inlineValue.IsCompletedSuccessfully ||
            await inline != Expected || await inlineValue != Expected)
            throw new InvalidOperationException("The completed input did not finish inline.");
        AsyncEvents.Log.Phase("CompletedInline");

        var gate = NewGate();
        Task<int> task = ReadTask(gate.Task);
        ValueTask<int> valueTask = ReadValueTask(gate.Task);
        if (task.IsCompleted || valueTask.IsCompleted)
            throw new InvalidOperationException("An operation completed before its gate was set.");
        AsyncEvents.Log.Phase("Suspended");
        gate.SetResult(Input);
        if (await task != Expected || await valueTask != Expected)
            throw new InvalidOperationException("An operation returned the wrong result after suspension.");
        AsyncEvents.Log.Phase("Resumed");

        using var source = new CancellationTokenSource();
        var canceled = NewGate();
        Task<int> canceledTask = ReadTask(canceled.Task);
        ValueTask<int> canceledValue = ReadValueTask(canceled.Task);
        if (canceledTask.IsCompleted || canceledValue.IsCompleted)
            throw new InvalidOperationException("The canceled path did not begin pending.");
        AsyncEvents.Log.Phase("CancellationPending");
        source.Cancel();
        canceled.SetCanceled(source.Token);
        await ObserveCancellation(new ValueTask<int>(canceledTask), source.Token);
        await ObserveCancellation(canceledValue, source.Token);
        if (!canceledTask.IsCanceled)
            throw new InvalidOperationException("The returned task did not transition to Canceled.");
        AsyncEvents.Log.Phase("CancellationObserved");

        var error = new InvalidOperationException("Fixture fault");
        Task<int> faulted = Task.FromException<int>(error);
        await ObserveFault(new ValueTask<int>(ReadTask(faulted)), error);
        await ObserveFault(ReadValueTask(faulted), error);
        AsyncEvents.Log.Phase("FaultObserved");

        Console.WriteLine("Inline, suspended, canceled and faulted cases verified for Task and ValueTask.");
    }

    private static async Task ObserveCancellation(ValueTask<int> value, CancellationToken expected)
    {
        try
        {
            _ = await value;
        }
        catch (OperationCanceledException e) when (e.CancellationToken == expected)
        {
            return;
        }
        throw new InvalidOperationException("Expected cancellation with the originating token.");
    }

    private static async Task ObserveFault(ValueTask<int> value, Exception expected)
    {
        try
        {
            _ = await value;
        }
        catch (Exception e) when (ReferenceEquals(e, expected))
        {
            return;
        }
        throw new InvalidOperationException("Expected the original exception.");
    }

    internal static async Task Inspect()
    {
        foreach (string name in new[] { nameof(ReadTask), nameof(ReadValueTask), nameof(StackEntry), nameof(StackChild) })
        {
            MethodInfo method = typeof(AsyncOperations).GetMethod(name, BindingFlags.Static | BindingFlags.NonPublic)!;
            var state = method.GetCustomAttribute<AsyncStateMachineAttribute>();
            var flags = method.GetMethodImplementationFlags();
            int ilSize = method.GetMethodBody()?.GetILAsByteArray()?.Length ?? 0;
            Console.WriteLine($"{name}: flags {flags} (0x{(int)flags:X}); state machine {state?.StateMachineType.Name ?? "(none)"}; IL bytes {ilSize}.");
        }
        var gate = NewGate();
        Task<int> result = StackEntry(gate.Task);
        if (result.IsCompleted)
            throw new InvalidOperationException("The stack fixture failed to suspend.");
        gate.SetResult(Input);
        if (await result != Expected)
            throw new InvalidOperationException("The stack fixture returned a different result.");
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static async Task<int> StackEntry(Task<int> gate) =>
        1 + await StackChild(gate).ConfigureAwait(false);

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static async Task<int> StackChild(Task<int> gate)
    {
        int value = await gate.ConfigureAwait(false);
        PrintLiveStack();
        return value;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void PrintLiveStack()
    {
        Console.WriteLine("Live managed stack inside the resumed operation:");
        Console.WriteLine(new StackTrace(fNeedFileInfo: false));
    }
}
