internal static class JoinProbe
{
    internal static async Task VerifyAsync()
    {
        var last = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var first = Task.FromException(new InvalidOperationException("first"));
        var stopped = Task.FromCanceled(new CancellationToken(true));
        Task group = Task.WhenAll(first, stopped, last.Task);
        using var observer = new CancellationTokenSource();
        Task wait = group.WaitAsync(observer.Token);
        observer.Cancel();
        try { await wait; }
        catch (OperationCanceledException) when (wait.IsCanceled) { }
        if (!wait.IsCanceled || group.IsCompleted || last.Task.IsCompleted)
            throw new InvalidOperationException("Unexpected completion before the last input.");
        Console.WriteLine("Observer canceled. Join pending. Last input pending.");

        last.SetException(new FormatException("last"));
        try { await group; }
        catch (Exception) when (group.IsFaulted) { }
        var errors = group.Exception?.InnerExceptions;
        if (errors is not { Count: 2 } || !errors.Contains(first.Exception!.InnerException!)
            || !errors.Contains(last.Task.Exception!.InnerException!))
            throw new InvalidOperationException("Expected both original exceptions.");
        Console.WriteLine("Join faulted. Both original exceptions verified.");

        Task control = Task.WhenAll(Task.CompletedTask, stopped);
        try { await control; }
        catch (OperationCanceledException) when (control.IsCanceled) { }
        if (!control.IsCanceled)
            throw new InvalidOperationException("Expected cancellation without faults.");
        Console.WriteLine("Control canceled. No faults.");
    }
}
