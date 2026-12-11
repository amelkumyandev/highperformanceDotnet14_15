string[] running = ["cache", "queue"];
string[] configured = ["cache", "worker"];
var rows = running.FullJoin(configured,
    name => name, name => name,
    (active, config) => (active, config));
foreach (var (active, config) in rows)
    Console.WriteLine($"{active ?? "missing"} / {config ?? "missing"}");
