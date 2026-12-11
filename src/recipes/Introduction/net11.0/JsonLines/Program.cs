using System.Text.Json;

using var output = new MemoryStream();
await JsonSerializer.SerializeAsyncEnumerable(output,
    new[] { 3, 5 }.ToAsyncEnumerable(), topLevelValues: true);

var bytes = output.GetBuffer().AsMemory(0, checked((int)output.Length));
using var view = new ReadOnlyMemoryStream(bytes);
using var reader = new StreamReader(view);
Console.Write(await reader.ReadToEndAsync());
