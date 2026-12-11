using ManagedVsOffHeap.NativeMemory;
using ManagedVsOffHeap.Storage;

namespace NativeSafety.Tests;

public sealed class NativePageSafetyTests
{
    [Fact]
    public void TestModeGuardsRemainValidAfterBoundaryWritesAndReads()
    {
        NativeMemoryLedger ledger = new();
        using NativePage page = new(1, 16, ledger, testMode: true);

        Assert.True(page.TestGuards());

        RecordHandle initialHandle = page.CreateHandle(0, 16);
        byte[] initialBytes = ReadBytes(page, initialHandle);
        Assert.All(initialBytes, value => Assert.Equal(0xCD, value));

        page.WriteBytes(0, [0x11]);
        page.WriteBytes(15, [0x22]);

        byte[] actual = ReadBytes(page, page.CreateHandle(0, 16));
        Assert.Equal(0x11, actual[0]);
        Assert.Equal(0x22, actual[^1]);
        Assert.True(page.TestGuards());
    }

    [Fact]
    public void InvalidRangesAreRejectedBeforeCallbackOrMemoryAccess()
    {
        NativeMemoryLedger ledger = new();
        using NativePage page = new(7, 16, ledger, testMode: true);
        CallbackCounter counter = new();
        RecordHandle[] invalidHandles =
        [
            new(page.PageId, 16, 1, page.Generation),
            new(page.PageId, 15, 2, page.Generation),
            new(page.PageId, uint.MaxValue, 1, page.Generation),
            new(page.PageId, uint.MaxValue, uint.MaxValue, page.Generation),
        ];

        foreach (RecordHandle handle in invalidHandles)
        {
            Assert.False(page.TryReadBytes(
                handle,
                counter,
                static (_, state) => state.Count++));
        }

        Assert.Throws<ArgumentOutOfRangeException>(() => page.WriteBytes(16, [0xEF]));
        Assert.Throws<ArgumentOutOfRangeException>(() => page.Fill(15, 2, 0xEF));

        Assert.Equal(0, counter.Count);
        Assert.Equal(invalidHandles.Length + 2, ledger.Snapshot(0).BoundsRejections);
        Assert.True(page.TestGuards());
    }

    [Fact]
    public void ZeroLengthRangeAtEndOfPageIsValidAndDoesNotDereferenceData()
    {
        NativeMemoryLedger ledger = new();
        using NativePage page = new(1, 8, ledger, testMode: true);
        RecordHandle handle = page.CreateHandle(8, 0);
        CallbackCounter counter = new();

        bool read = page.TryReadBytes(
            handle,
            counter,
            static (value, state) =>
            {
                Assert.True(value.IsEmpty);
                state.Count++;
            });

        Assert.True(read);
        Assert.Equal(1, counter.Count);
        Assert.True(page.TestGuards());
    }

    [Fact]
    public void WrongAndZeroGenerationsAreRejectedWithoutInvokingReader()
    {
        NativeMemoryLedger ledger = new();
        using NativePage page = new(19, 8, ledger, testMode: true);
        page.WriteBytes(0, [1, 2, 3, 4]);
        CallbackCounter counter = new();
        RecordHandle zeroGeneration = new(page.PageId, 0, 4, 0);
        RecordHandle wrongGeneration = new(page.PageId, 0, 4, page.Generation + 1);

        Assert.False(page.TryReadBytes(zeroGeneration, counter, static (_, state) => state.Count++));
        Assert.False(page.TryReadBytes(wrongGeneration, counter, static (_, state) => state.Count++));

        Assert.Equal(0, counter.Count);
        Assert.Equal(2, ledger.Snapshot(0).GenerationMismatches);
        Assert.True(page.TestGuards());
    }

    [Fact]
    public void CorruptedHandleShapesAreRejectedBeforeReaderInvocation()
    {
        NativeMemoryLedger ledger = new();
        using NativePage page = new(23, 32, ledger, testMode: true);
        CallbackCounter counter = new();
        RecordHandle[] corruptedHandles =
        [
            default,
            new(-1, 0, 1, page.Generation),
            new(page.PageId + 1, 0, 1, page.Generation),
            new(page.PageId, 0, 1, 0),
            new(page.PageId, 0, 1, page.Generation + 1),
            new(page.PageId, 31, 2, page.Generation),
            new(page.PageId, uint.MaxValue, 2, page.Generation),
        ];

        foreach (RecordHandle handle in corruptedHandles)
        {
            Assert.False(page.TryReadBytes(
                handle,
                counter,
                static (_, state) => state.Count++));
        }

        RecordHandle wrongUnmanagedLength = new(page.PageId, 0, 3, page.Generation);
        Assert.False(page.TryReadUnmanaged<int>(wrongUnmanagedLength, out _));
        Assert.Equal(0, counter.Count);
        Assert.True(page.TestGuards());
    }

    private static byte[] ReadBytes(NativePage page, RecordHandle handle)
    {
        ByteCapture capture = new();
        Assert.True(page.TryReadBytes(
            handle,
            capture,
            static (value, state) => state.Value = value.ToArray()));
        return Assert.IsType<byte[]>(capture.Value);
    }

    private sealed class CallbackCounter
    {
        internal int Count { get; set; }
    }

    private sealed class ByteCapture
    {
        internal byte[]? Value { get; set; }
    }
}
