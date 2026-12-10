using System.Runtime.InteropServices;
using BenchmarkDotNet.Running;

if (!OperatingSystem.IsWindows() || RuntimeInformation.ProcessArchitecture != Architecture.X64)
    throw new PlatformNotSupportedException("This native fixture requires Windows x64.");

if (!File.Exists(Path.Combine(AppContext.BaseDirectory, "chapter15_native.dll")))
    throw new FileNotFoundException("Run native/build-native.ps1, then rebuild the project.");

switch (args)
{
    case ["--verify"]:
        Verify();
        return 0;
    case ["--hold", "pin"]:
        InteropProbe.HoldPinned();
        return 0;
    case ["--hold", "copy"]:
        InteropProbe.HoldCopied();
        return 0;
    default:
        BenchmarkSwitcher.FromAssembly(typeof(BoundaryBenchmarks).Assembly).Run(args);
        return 0;
}

static unsafe void Verify()
{
    foreach (int length in new[] { 1, 64, 4_096 })
    {
        var cases = new BoundaryBenchmarks { Length = length };
        cases.SetUp();
        cases.CleanUp();
    }

    if (NativeMethods.SumDll(null, 0) != 0 || NativeMethods.SumGenerated(null, 0) != 0 ||
        NativeMethods.AddDll(uint.MaxValue, 1) != 0 || NativeMethods.AddGenerated(uint.MaxValue, 1) != 0)
        throw new InvalidOperationException("An empty batch or unsigned wraparound differed.");

    var owner = new NativeBuffer(1);
    var expected = new InvalidOperationException("Fixture failure after the copy.");
    try
    {
        using (owner)
        {
            try
            {
                owner.CopyAndSum([1, 2]);
                throw new InvalidOperationException("The length check did not reject a mismatched buffer.");
            }
            catch (ArgumentException e) when (e.ParamName == "source")
            {
            }

            if (owner.CopyAndSum([17]) != 17)
                throw new InvalidOperationException("The valid single value did not survive the copy.");
            throw expected;
        }
    }
    catch (InvalidOperationException e) when (ReferenceEquals(e, expected))
    {
    }

    if (!owner.IsClosed)
        throw new InvalidOperationException("The owner did not close after the exceptional path.");

    Console.WriteLine("All checksums, empty batches, unsigned wraparound, length rejection, and exceptional disposal verified.");
}
