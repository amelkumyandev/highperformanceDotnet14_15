byte[] frame = [16, 4, 5];
Console.WriteLine(frame.Header());

static class FrameExtensions
{
    extension(ReadOnlySpan<byte> bytes)
    {
        public byte Header() => bytes[0];
    }
}
