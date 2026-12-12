using System.Diagnostics.Tracing;

[EventSource(Name = "HPNet-Ch18-Control")]
internal sealed class ControlTrace : EventSource
{
    internal static ControlTrace Log { get; } = new();

    [Event(1)]
    public void Session(string connectionId, int sessionId, int clientPort, long frequency) =>
        WriteEvent(1, connectionId, sessionId, clientPort, frequency);

    [Event(2)]
    public void Block(int connections, string workload, string library, int round, string phase) =>
        WriteEvent(2, connections, workload, library, round, phase);

    [Event(3)]
    public void Request(int index, long started, long completed) => WriteEvent(3, (object)index, started, completed);
}
