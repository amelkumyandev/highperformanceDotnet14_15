using System.Buffers.Binary;
using System.Reflection;
using System.Reflection.Metadata;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

if (args is ["--inspect"])
{
    new SpanMigrationBenchmarks().Verify();
    MethodInfo callSite = typeof(SpanMigrationBenchmarks).GetMethod(nameof(SpanMigrationBenchmarks.ImplicitReceiver))!;
    byte[] il = callSite.GetMethodBody()!.GetILAsByteArray()!;
    Console.WriteLine($"Call-site IL: {Convert.ToHexString(il)}");

    int offset = 0;
    while (offset < il.Length)
    {
        var opcode = (ILOpCode)il[offset++];
        switch (opcode)
        {
            case ILOpCode.Ldarg_0:
            case ILOpCode.Ret:
                break;
            case ILOpCode.Ldfld:
                offset += sizeof(int);
                break;
            case ILOpCode.Call:
                int token = BinaryPrimitives.ReadInt32LittleEndian(il.AsSpan(offset, sizeof(int)));
                offset += sizeof(int);
                MethodBase target = callSite.Module.ResolveMethod(token)!;
                Console.WriteLine($"Call: {target.DeclaringType}::{target}");
                break;
            default:
                throw new InvalidOperationException($"Unexpected opcode {opcode} in the sample call site.");
        }
    }

    byte[]? missing = null;
    try
    {
        Console.WriteLine($"Null array: {missing!.SumBytes()}.");
    }
    catch (NullReferenceException)
    {
        Console.WriteLine("Null array: NullReferenceException.");
    }
}
else
{
    BenchmarkSwitcher.FromAssembly(typeof(SpanMigrationBenchmarks).Assembly).Run(args);
}

[MemoryDiagnoser]
public class SpanMigrationBenchmarks
{
    private readonly byte[] packet = Enumerable.Range(0, 128).Select(i => (byte)i).ToArray();

    [GlobalSetup]
    public void Verify()
    {
        if (PinnedEnumerable() != 8_128 || PinnedSpan() != 8_128 || ImplicitReceiver() != 8_128)
            throw new InvalidOperationException("The overloads produced different payload totals.");
    }

    [Benchmark(Baseline = true)]
    public int PinnedEnumerable() => ((IEnumerable<byte>)packet).SumBytes();

    [Benchmark]
    public int PinnedSpan() => ((ReadOnlySpan<byte>)packet).SumBytes();

    [Benchmark]
    public int ImplicitReceiver() => packet.SumBytes();
}

internal static class PayloadOperations
{
    public static int SumBytes(this IEnumerable<byte> payload)
    {
        int total = 0;
        foreach (byte value in payload)
            total += value;
        return total;
    }

    public static int SumBytes(this ReadOnlySpan<byte> payload)
    {
        int total = 0;
        foreach (byte value in payload)
            total += value;
        return total;
    }
}
