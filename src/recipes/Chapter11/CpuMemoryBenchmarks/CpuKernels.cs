using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

internal readonly record struct Chapter11Sample(
    uint Value, uint Status, long Timestamp, long SensorId, long Sequence);

internal sealed class SampleColumns(int count)
{
    internal readonly uint[] Values = new uint[count];
    internal readonly uint[] Statuses = new uint[count];
    internal readonly long[] Timestamps = new long[count];
    internal readonly long[] SensorIds = new long[count];
    internal readonly long[] Sequences = new long[count];

    internal Chapter11Sample At(int index) => new(
        Values[index], Statuses[index], Timestamps[index], SensorIds[index], Sequences[index]);
}

internal static class TelemetryLayouts
{
    internal static (Chapter11Sample[] Rows, SampleColumns Columns) Create(int count)
    {
        var rows = new Chapter11Sample[count];
        var columns = new SampleColumns(count);
        ulong expected = 0;
        for (int i = 0; i < count; i++)
        {
            var sample = new Chapter11Sample((uint)(17 * i & 1_023), (uint)(i & 3),
                638_000_000_000_000_000L + i * 500L, i & 127, i + 1L);
            rows[i] = sample;
            columns.Values[i] = sample.Value;
            columns.Statuses[i] = sample.Status;
            columns.Timestamps[i] = sample.Timestamp;
            columns.SensorIds[i] = sample.SensorId;
            columns.Sequences[i] = sample.Sequence;
            expected += sample.Value;
        }

        for (int i = 0; i < count; i++)
        {
            if (rows[i] != columns.At(i))
                throw new InvalidOperationException("The two layouts contain different records.");
        }
        if (SumRows(rows) != expected || SumValues(columns.Values) != expected)
            throw new InvalidOperationException("The hot-column scan did not produce the expected sum.");

        return (rows, columns);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static ulong SumRows(Chapter11Sample[] rows)
    {
        ulong sum = 0;
        foreach (ref readonly Chapter11Sample row in rows.AsSpan())
            sum += row.Value;
        return sum;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static ulong SumValues(uint[] values)
    {
        ulong sum = 0;
        foreach (uint value in values)
            sum += value;
        return sum;
    }
}

internal static class SimdChecksums
{
    internal static string SelectedPath => Avx2.IsSupported ? "AVX2" :
        Vector.IsHardwareAccelerated ? "portable vector" : "scalar";

    internal static uint[] CreateInput(int count)
    {
        var input = new uint[count];
        for (int i = 0; i < count; i++)
            input[i] = unchecked(0x9E37_79B9u * (uint)(i + 1));
        return input;
    }

    internal static void Verify(ReadOnlySpan<uint> input)
    {
        ulong reference = 0;
        foreach (uint value in input)
            reference += value;
        uint expected = unchecked((uint)reference);
        if (SumScalar(input) != expected || SumVector(input) != expected || SumBest(input) != expected)
            throw new InvalidOperationException($"Checksum mismatch at length {input.Length}.");
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static uint SumScalar(ReadOnlySpan<uint> input)
    {
        uint sum = 0;
        foreach (uint value in input)
            sum = unchecked(sum + value);
        return sum;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static uint SumVector(ReadOnlySpan<uint> input)
    {
        if (!Vector.IsHardwareAccelerated)
            return SumScalar(input);

        Vector<uint> accumulator = Vector<uint>.Zero;
        int i = 0;
        for (; i <= input.Length - Vector<uint>.Count; i += Vector<uint>.Count)
            accumulator += new Vector<uint>(input.Slice(i));

        return unchecked(Vector.Sum(accumulator) + SumScalar(input[i..]));
    }

    internal static uint SumBest(ReadOnlySpan<uint> input) =>
        Avx2.IsSupported ? SumAvx2(input) : SumVector(input);

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static uint SumAvx2(ReadOnlySpan<uint> input)
    {
        Vector256<uint> accumulator = Vector256<uint>.Zero;
        ref uint start = ref MemoryMarshal.GetReference(input);
        int i = 0;
        for (; i <= input.Length - Vector256<uint>.Count; i += Vector256<uint>.Count)
        {
            var current = Vector256.LoadUnsafe(ref start, (nuint)i);
            accumulator = Avx2.Add(accumulator, current);
        }

        return unchecked(Vector256.Sum(accumulator) + SumScalar(input[i..]));
    }
}
