string[] keys = ["CACHE", "cache"];
HashSet<string> routes = [with(StringComparer.OrdinalIgnoreCase), .. keys];
Console.WriteLine(routes.Count);
