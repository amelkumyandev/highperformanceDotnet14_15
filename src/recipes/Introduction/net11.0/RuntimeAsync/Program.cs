Console.WriteLine(await ReadAsync());

static async Task<int> ReadAsync()
{
    await Task.Yield();
    return 42;
}
