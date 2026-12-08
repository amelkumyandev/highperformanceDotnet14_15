using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

string mode = args.Length == 0 ? "loop" : args[0];
if (args.Length > 1 || mode is not ("loop" or "calls"))
{
    Console.Error.WriteLine("Usage: TieringAudit [loop|calls]");
    return 2;
}

const int recordsPerPattern = 128;
int records = mode == "loop" ? 1_048_576 : recordsPerPattern;
int calls = mode == "loop" ? 1 : 500_000;
var payloadBytes = new int[records];
for (int index = 0; index < payloadBytes.Length; index++)
{
    payloadBytes[index] = index % recordsPerPattern + 1;
}

long observed = 0;
for (int call = 0; call < calls; call++)
{
    observed += PacketAccounting.SumPayloadBytes(payloadBytes);
}

// Each complete pattern is the arithmetic series from 1 through 128.
long bytesPerPattern = (long)recordsPerPattern * (recordsPerPattern + 1) / 2;
long expected = bytesPerPattern * (records / recordsPerPattern) * calls;
if (observed != expected)
{
    throw new InvalidOperationException($"Expected {expected} total payload bytes, got {observed}.");
}

Console.WriteLine($"{RuntimeInformation.FrameworkDescription}, {RuntimeInformation.ProcessArchitecture}");
Console.WriteLine($"Mode: {mode}. Calls: {calls}. Records per call: {records}. Payload bytes: {observed}.");
return 0;

internal static class PacketAccounting
{
    // Keep this method visible as a separate body in the diagnostic listing.
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static long SumPayloadBytes(int[] payloadBytes)
    {
        long sum = 0;
        for (int index = 0; index < payloadBytes.Length; index++)
        {
            sum += payloadBytes[index];
        }

        return sum;
    }
}
