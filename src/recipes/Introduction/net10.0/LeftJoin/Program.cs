string[] requested = ["cache", "queue"];
Setting[] configured = [new("cache", 64)];
var rows = requested.LeftJoin(configured,
    name => name, setting => setting.Name,
    (name, setting) => (name, Limit: setting?.Limit ?? 1));
foreach (var row in rows)
    Console.WriteLine($"{row.name}: {row.Limit}");

sealed record Setting(string Name, int Limit);
