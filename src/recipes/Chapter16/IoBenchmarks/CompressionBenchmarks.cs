using System.IO.Compression;
using BenchmarkDotNet.Attributes;

public enum PayloadKind
{
    Repetitive,
    Pseudorandom
}

[MemoryDiagnoser]
public class CompressionBenchmarks
{
    private const int PayloadBytes = 65_536;
    private byte[] payload = null!;
    private MemoryStream destination = null!;

    [Params(PayloadKind.Repetitive, PayloadKind.Pseudorandom)]
    public PayloadKind Workload { get; set; }

    [GlobalSetup]
    public void SetUp()
    {
        payload = CreatePayload(Workload);
        destination = new MemoryStream(PayloadBytes * 2);
        try
        {
            CheckCodecs(print: false);
        }
        catch
        {
            destination.Dispose();
            throw;
        }
    }

    [GlobalCleanup]
    public void CleanUp() => destination.Dispose();

    [Benchmark(Baseline = true)]
    public int GzipFastest() => Encode(Codec.Gzip);

    [Benchmark]
    public int BrotliFastest() => Encode(Codec.Brotli);

    [Benchmark]
    public int ZstandardFastest() => Encode(Codec.Zstandard);

    private int Encode(Codec codec)
    {
        destination.SetLength(0);
        destination.Position = 0;
        using (Stream encoder = CreateEncoder(codec, destination))
            encoder.Write(payload);
        return checked((int)destination.Length);
    }

    private static Stream CreateEncoder(Codec codec, Stream target) => codec switch
    {
        Codec.Gzip => new GZipStream(target, CompressionLevel.Fastest, leaveOpen: true),
        Codec.Brotli => new BrotliStream(target, CompressionLevel.Fastest, leaveOpen: true),
        Codec.Zstandard => new ZstandardStream(target, CompressionLevel.Fastest, leaveOpen: true),
        _ => throw new ArgumentOutOfRangeException(nameof(codec))
    };

    private static byte[] CreatePayload(PayloadKind kind)
    {
        var bytes = new byte[PayloadBytes];
        if (kind == PayloadKind.Pseudorandom)
        {
            new Random(1616).NextBytes(bytes);
            return bytes;
        }
        ReadOnlySpan<byte> pattern =
            "{\"site\":\"north\",\"reading\":21,\"unit\":\"Celsius\"}\n"u8;
        for (int offset = 0; offset < bytes.Length; offset += pattern.Length)
            pattern[..Math.Min(pattern.Length, bytes.Length - offset)].CopyTo(bytes.AsSpan(offset));
        return bytes;
    }

    internal static void Verify()
    {
        foreach (PayloadKind kind in Enum.GetValues<PayloadKind>())
        {
            var fixture = new CompressionBenchmarks { Workload = kind };
            fixture.SetUp();
            try
            {
                fixture.CheckCodecs(print: true);
            }
            finally
            {
                fixture.CleanUp();
            }
        }
    }

    private void CheckCodecs(bool print)
    {
        foreach (Codec codec in Enum.GetValues<Codec>())
        {
            int bytes = Encode(codec);
            destination.Position = 0;
            using Stream decoder = codec switch
            {
                Codec.Gzip => new GZipStream(destination, CompressionMode.Decompress, leaveOpen: true),
                Codec.Brotli => new BrotliStream(destination, CompressionMode.Decompress, leaveOpen: true),
                Codec.Zstandard => new ZstandardStream(destination, CompressionMode.Decompress, leaveOpen: true),
                _ => throw new ArgumentOutOfRangeException(nameof(codec))
            };
            using var decoded = new MemoryStream();
            decoder.CopyTo(decoded);
            if (!decoded.GetBuffer().AsSpan(0, (int)decoded.Length).SequenceEqual(payload))
                throw new InvalidOperationException("Compression round trip changed the input bytes.");
            if (destination.Capacity != PayloadBytes * 2)
                throw new InvalidOperationException("The encoding grew the reusable destination.");
            if (print)
                Console.WriteLine($"CODEC workload={Workload} codec={codec} input={payload.Length} encoded={bytes}");
        }
    }

    private enum Codec { Gzip, Brotli, Zstandard }
}
