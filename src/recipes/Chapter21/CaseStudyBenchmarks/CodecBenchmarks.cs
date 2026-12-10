using System.Text.Json;
using System.Text.Json.Serialization;
using Avro;
using Avro.Generic;
using Avro.IO;
using BenchmarkDotNet.Attributes;
using CaseStudy.Wire;
using Google.Protobuf;

[MemoryDiagnoser]
public class CodecBenchmarks
{
    internal const int BatchSize = 128;
    private static readonly Reading[] Input = Reading.Create(BatchSize);
    private static WireBuffer[]? retained;

    [Benchmark(Baseline = true)]
    public Reading[] Json() => ReadingCodecs.FromJson(ReadingCodecs.Json(Input));

    [Benchmark]
    public Reading[] Protobuf() => ReadingCodecs.FromProtobuf(ReadingCodecs.Protobuf(Input));

    [Benchmark]
    public Reading[] AvroBinary() => ReadingCodecs.FromAvro(ReadingCodecs.Avro(Input));

    internal static void Verify()
    {
        Check("Json", ReadingCodecs.Json(Input), ReadingCodecs.FromJson);
        Check("Protobuf", ReadingCodecs.Protobuf(Input), ReadingCodecs.FromProtobuf);
        Check("AvroBinary", ReadingCodecs.Avro(Input), ReadingCodecs.FromAvro);
    }

    private static void Check(string name, byte[] data, Func<byte[], Reading[]> read)
    {
        if (!read(data).AsSpan().SequenceEqual(Input))
            throw new InvalidOperationException($"The {name} record sequence differs.");
        Console.WriteLine($"CODEC name={name} matched={Input.Length} bytes={data.Length}");
    }

    internal static void Hold(bool json)
    {
        const int queuedBatches = 64;
        retained = new WireBuffer[queuedBatches];
        for (int i = 0; i < retained.Length; i++)
            retained[i] = new WireBuffer(json ? ReadingCodecs.Json(Input) : ReadingCodecs.Protobuf(Input));
        CheckQueue(json);
        GC.Collect(2, GCCollectionMode.Forced, blocking: true, compacting: true);
        Console.WriteLine($"READY PID {Environment.ProcessId} json={json} batches={retained.Length} records={retained.Length * BatchSize} payload={retained.Sum(b => b.Data.Length)}");
        Console.ReadLine();
        CheckQueue(json);
        Console.WriteLine($"VERIFIED {retained.Length} owned batches after capture.");
        retained = null;
    }

    private static void CheckQueue(bool json)
    {
        if (retained is null || retained.Any(b =>
            !(json ? ReadingCodecs.FromJson(b.Data) : ReadingCodecs.FromProtobuf(b.Data))
                .AsSpan().SequenceEqual(Input)))
            throw new InvalidOperationException("A retained batch differs.");
    }
}

internal sealed record WireBuffer(byte[] Data);

internal static class ReadingCodecs
{
    internal static byte[] Json(Reading[] rows) =>
        JsonSerializer.SerializeToUtf8Bytes(rows, ReadingJson.Default.ReadingArray);

    internal static Reading[] FromJson(byte[] payload) =>
        JsonSerializer.Deserialize(payload, ReadingJson.Default.ReadingArray)
        ?? throw new InvalidDataException("A batch is required.");

    internal static byte[] Protobuf(Reading[] rows)
    {
        var batch = new ReadingBatch();
        foreach (var row in rows)
            batch.Readings.Add(row.ToWire());
        return batch.ToByteArray();
    }

    internal static Reading[] FromProtobuf(byte[] payload) =>
        ReadingBatch.Parser.ParseFrom(payload).Readings.Select(Reading.FromWire).ToArray();

    private const string AvroSchema = """
        {"type":"record","name":"ReadingBatch","fields":[{"name":"readings","type":{
          "type":"array","items":{"type":"record","name":"Reading","fields":[
            {"name":"sequence","type":"int"},{"name":"unixMillis","type":"long"},
            {"name":"milliUnits","type":"int"},{"name":"device","type":"string"}
          ]}}}]}
        """;
    private static readonly RecordSchema BatchSchema = (RecordSchema)Schema.Parse(AvroSchema);
    private static readonly RecordSchema RowSchema =
        (RecordSchema)((ArraySchema)BatchSchema.Fields[0].Schema).ItemSchema;
    private static readonly GenericDatumWriter<GenericRecord> Writer = new(BatchSchema);
    private static readonly GenericDatumReader<GenericRecord> Reader = new(BatchSchema, BatchSchema);

    internal static byte[] Avro(Reading[] rows)
    {
        var values = new GenericRecord[rows.Length];
        for (int i = 0; i < rows.Length; i++)
        {
            var fields = new GenericRecord(RowSchema);
            fields.Add("sequence", rows[i].Sequence);
            fields.Add("unixMillis", rows[i].UnixMillis);
            fields.Add("milliUnits", rows[i].MilliUnits);
            fields.Add("device", rows[i].Device);
            values[i] = fields;
        }
        var batch = new GenericRecord(BatchSchema);
        batch.Add("readings", values);
        using var stream = new MemoryStream();
        Writer.Write(batch, new BinaryEncoder(stream));
        return stream.ToArray();
    }

    internal static Reading[] FromAvro(byte[] payload)
    {
        using var stream = new MemoryStream(payload, writable: false);
        var batch = Reader.Read(null!, new BinaryDecoder(stream));
        return ((object[])batch["readings"]).Cast<GenericRecord>().Select(
            static r => new Reading((int)r["sequence"], (long)r["unixMillis"],
                (int)r["milliUnits"], (string)r["device"])).ToArray();
    }
}

[JsonSerializable(typeof(Reading[]))]
internal partial class ReadingJson : JsonSerializerContext;
