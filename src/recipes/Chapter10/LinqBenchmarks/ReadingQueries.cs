internal readonly record struct Chapter10Reading(int Points, bool Published);

internal static class ReadingQueries
{
    internal static Chapter10Reading[] Create(int length)
    {
        var result = new Chapter10Reading[length];
        for (int i = 0; i < result.Length; i++)
            result[i] = new(3 * i + 11, i % 4 == 0);
        return result;
    }

    internal static IEnumerable<int> Project(Chapter10Reading[] source) =>
        source.Where(static reading => reading.Published)
              .Select(static reading => reading.Points);

    internal static int Verify(IEnumerable<int> values, int sourceLength)
    {
        int expectedCount = (sourceLength + 3) / 4;
        int count = 0;
        foreach (int value in values)
        {
            int expected = 12 * count + 11;
            if (count >= expectedCount || value != expected)
                throw new InvalidOperationException("An element differed from the expected ordered projection.");
            count++;
        }

        if (count != expectedCount)
            throw new InvalidOperationException("The projection length differed.");
        return count;
    }
}
