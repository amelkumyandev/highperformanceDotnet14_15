using System.Buffers;
using System.IO.Pipelines;
using System.Text.Json;

var input = new ReadOnlySequence<byte>("""{"Id":42}"""u8.ToArray());
PipeReader reader = PipeReader.Create(input);
try
{
    Reading? item = await JsonSerializer.DeserializeAsync<Reading>(
        reader, JsonSerializerOptions.Strict);
    Console.WriteLine(item?.Id);
}
finally
{
    await reader.CompleteAsync();
}
sealed record Reading(int Id);
