using CaseStudy.Wire;

public sealed record Reading(int Sequence, long UnixMillis, int MilliUnits, string Device)
{
    internal static Reading[] Create(int count) => Enumerable.Range(1, count).Select(static i =>
        new Reading(i, 1_766_000_000_000L + i * 125, (i * 37 % 2000) - 1000, $"meter-{i % 16:D2}")).ToArray();

    internal ReadingMessage ToWire() => new()
    {
        Sequence = Sequence,
        UnixMillis = UnixMillis,
        MilliUnits = MilliUnits,
        Device = Device
    };

    internal static Reading FromWire(ReadingMessage value) =>
        new(value.Sequence, value.UnixMillis, value.MilliUnits, value.Device);
}
