using System.Data.Common;
using System.Text.Json;
using System.Xml.Linq;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

internal static class SqlPlanProbe
{
    internal static async Task RunAsync(string directory)
    {
        Directory.CreateDirectory(directory);
        foreach (int count in new[] { 8, 40 })
        {
            foreach (var (name, mode) in new[]
            {
                ("PaddedScalars", ParameterTranslationMode.MultipleParameters),
                ("JsonParameter", ParameterTranslationMode.Parameter),
                ("InlineConstants", ParameterTranslationMode.Constant)
            })
            {
                var capture = new ReaderCapture();
                var options = ChapterDb.Options(capture);
                int[] ids = CollectionBenchmarks.MakeIds(count);
                CollectionBenchmarks.Check(ids, await CollectionBenchmarks.ReadAsync(options, ids, mode));
                CommandSnapshot command = capture.Take();
                int[] alternate = CollectionBenchmarks.MakeIds(count, offset: 1);
                CollectionBenchmarks.Check(alternate, await CollectionBenchmarks.ReadAsync(options, alternate, mode));
                CommandSnapshot second = capture.Take();
                bool sameText = command.Text == second.Text;
                if (sameText != (mode != ParameterTranslationMode.Constant))
                    throw new InvalidOperationException("Unexpected SQL text stability for different IDs.");
                bool expectedShape = mode switch
                {
                    ParameterTranslationMode.MultipleParameters => command.Parameters.Length >= count &&
                        command.Parameters.All(p => p.SqlDbType == System.Data.SqlDbType.Int),
                    ParameterTranslationMode.Parameter => command.Parameters.Length == 1 &&
                                                          command.Text.Contains("OPENJSON", StringComparison.Ordinal),
                    ParameterTranslationMode.Constant => command.Parameters.Length == 0,
                    _ => false
                };
                if (!expectedShape)
                    throw new InvalidOperationException($"The generated SQL did not match case {name}-{count}.");
                await ReplayAsync(directory, $"{name}-{count}", command, count, 2, sameText);
                await File.WriteAllTextAsync(Path.Combine(directory, $"{name}-{count}.alternate.sql"), second.Text);
            }
        }

        const int endId = ProjectionBenchmarks.EndId;
        var projection = new ReaderCapture();
        var queryOptions = ChapterDb.Options(interceptor: projection);
        ProjectionBenchmarks.Check(endId, await ProjectionBenchmarks.ReadEntitiesAsync(queryOptions, endId));
        await ReplayAsync(directory, "EntityGraph", projection.Take(), endId * ChapterDb.LinesPerOrder, 7);
        ProjectionBenchmarks.Check(endId, await ProjectionBenchmarks.ReadProjectionAsync(queryOptions, endId));
        await ReplayAsync(directory, "ProjectedTotals", projection.Take(), endId, 3);
    }

    private static async Task ReplayAsync(string directory, string name, CommandSnapshot snapshot,
        int expectedRows, int expectedColumns, bool? sameText = null)
    {
        var info = new List<string>();
        await using var connection = new SqlConnection(ChapterDb.ConnectionString);
        connection.InfoMessage += (_, args) => info.Add(args.Message);
        await connection.OpenAsync();
        await using var settings = new SqlCommand(
            "SET LANGUAGE us_english; SET STATISTICS IO ON; SET STATISTICS XML ON;", connection);
        await settings.ExecuteNonQueryAsync();
        string? plan = null;
        int rows = 0;
        int columns;
        try
        {
            await using var run = new SqlCommand(snapshot.Text, connection);
            run.Parameters.AddRange(snapshot.Parameters);
            await using var reader = await run.ExecuteReaderAsync();
            columns = reader.FieldCount;
            while (await reader.ReadAsync())
                rows++;
            if (await reader.NextResultAsync() && await reader.ReadAsync())
                plan = reader.GetString(0);
        }
        finally
        {
            settings.CommandText = "SET STATISTICS XML OFF; SET STATISTICS IO OFF;";
            await settings.ExecuteNonQueryAsync();
        }
        if (rows != expectedRows || columns != expectedColumns || plan is null ||
            !info.Any(message => message.Contains("logical reads", StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException($"{name} expected {expectedRows}x{expectedColumns}, observed {rows}x{columns} with plan={plan is not null}.");

        var xml = XDocument.Parse(plan);
        var ns = xml.Root!.Name.Namespace;
        if (!xml.Descendants(ns + "RunTimeCountersPerThread").Any())
            throw new InvalidOperationException("The captured plan has no execution counters.");
        string stem = Path.Combine(directory, name);
        await File.WriteAllTextAsync(stem + ".sql", snapshot.Text);
        await File.WriteAllTextAsync(stem + ".sqlplan", plan);
        await File.WriteAllLinesAsync(stem + ".io.txt", info);
        await File.WriteAllTextAsync(stem + ".json", JsonSerializer.Serialize(new
        {
            name, rows, columns, sameText,
            parameters = snapshot.Parameters.Select(p => new { p.ParameterName, Type = p.SqlDbType.ToString(), p.Size, p.Value })
        }, new JsonSerializerOptions { WriteIndented = true }));
        Console.WriteLine($"PLAN case={name} sql-rows={rows} sql-columns={columns} parameters={snapshot.Parameters.Length} same-text={sameText?.ToString() ?? "n/a"}");
    }

    private sealed record CommandSnapshot(string Text, SqlParameter[] Parameters);

    private sealed class ReaderCapture : DbCommandInterceptor
    {
        private CommandSnapshot? current;

        internal CommandSnapshot Take()
        {
            CommandSnapshot captured = current ??
                throw new InvalidOperationException("Expected a real EF reader command.");
            current = null;
            return captured;
        }

        public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
            DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result,
            CancellationToken cancellationToken = default)
        {
            if (current is not null)
                throw new InvalidOperationException("The recipe expects one reader command.");
            current = new CommandSnapshot(command.CommandText, command.Parameters.Cast<SqlParameter>()
                .Select(p => (SqlParameter)((ICloneable)p).Clone()).ToArray());
            return ValueTask.FromResult(result);
        }
    }
}
