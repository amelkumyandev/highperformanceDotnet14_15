using System.Buffers;
using System.Globalization;
using System.IO.Pipelines;
using System.Text;
using System.Text.Json;

public readonly record struct RecordSummary(int Count, long Checksum);

internal static class Ndjson
{
    internal const int Records = 2048;
    internal const int MaxRecordBytes = 1024;
    internal static readonly RecordSummary Expected = new(Records,
        Enumerable.Range(0, Records).Sum(id => RowChecksum(id, ValueFor(id))));

    internal static byte[] Create()
    {
        var text = new StringBuilder();
        for (int id = 0; id < Records; id++)
        {
            text.Append(CultureInfo.InvariantCulture,
                $"{{\"id\":{id},\"value\":{ValueFor(id)},\"note\":\"temperature/forecast São Paulo\"}}\n");
        }
        return Encoding.UTF8.GetBytes(text.ToString());
    }

    internal static long RowChecksum(int id, int value) => 31L * id + value;

    private static int ValueFor(int id) => (id * 17) % 997;

    internal static void Check(RecordSummary result)
    {
        if (result != Expected)
            throw new InvalidOperationException("The record count or checksum differs.");
    }

    internal static async ValueTask<RecordSummary> ReadAsync(
        PipeReader reader, bool flatten, CancellationToken cancellationToken = default,
        Action<int, int>? verifyFields = null)
    {
        int count = 0;
        long checksum = 0;
        try
        {
            while (true)
            {
                ReadResult result = await reader.ReadAsync(cancellationToken);
                ReadOnlySequence<byte> buffer = result.Buffer;
                SequencePosition consumed = buffer.Start;
                try
                {
                    if (result.IsCanceled)
                        throw new OperationCanceledException(cancellationToken);
                    long bytes = ParseAvailable(ReadView(buffer, flatten), result.IsCompleted,
                        ref count, ref checksum, verifyFields);
                    consumed = buffer.GetPosition(bytes);
                }
                finally
                {
                    reader.AdvanceTo(consumed, buffer.End);
                }
                if (result.IsCompleted)
                    return new(count, checksum);
            }
        }
        finally
        {
            await reader.CompleteAsync();
        }
    }

    internal static ReadOnlySequence<byte> ReadView(ReadOnlySequence<byte> buffer, bool flatten) =>
        flatten && !buffer.IsSingleSegment ? new(buffer.ToArray()) : buffer;

    private static long ParseAvailable(ReadOnlySequence<byte> view, bool completed,
        ref int count, ref long checksum, Action<int, int>? verifyFields)
    {
        var input = new SequenceReader<byte>(view);
        while (input.TryReadTo(out ReadOnlySequence<byte> line, (byte)'\n'))
        {
            if (line.Length > MaxRecordBytes)
                throw new InvalidDataException("The record exceeds the fixture limit.");
            var json = line.IsSingleSegment
                ? new Utf8JsonReader(line.FirstSpan)
                : new Utf8JsonReader(line);
            var (id, value) = ParseRecord(ref json);
            verifyFields?.Invoke(id, value);
            checksum += RowChecksum(id, value);
            count++;
        }
        if (input.Remaining > MaxRecordBytes || (completed && input.Remaining != 0))
            throw new InvalidDataException("A partial record is oversized or missing its newline.");
        return input.Consumed;
    }

    private static (int Id, int Value) ParseRecord(ref Utf8JsonReader json)
    {
        if (!json.Read() || json.TokenType != JsonTokenType.StartObject)
            throw new JsonException("Each line must be a JSON object.");

        int? id = null;
        int? value = null;
        while (json.Read() && json.TokenType == JsonTokenType.PropertyName)
        {
            bool readId = json.ValueTextEquals("id"u8);
            bool readValue = json.ValueTextEquals("value"u8);
            if (!json.Read())
                throw new JsonException("Missing property value.");
            if (readId && id is null)
                id = json.GetInt32();
            else if (readValue && value is null)
                value = json.GetInt32();
            else if (readId || readValue)
                throw new JsonException("Repeated numeric field.");
            else
                json.Skip();
        }
        if (json.TokenType != JsonTokenType.EndObject || json.Read() ||
            id is null || value is null)
            throw new JsonException("Expected one object containing id and value.");
        return (id.Value, value.Value);
    }
}
