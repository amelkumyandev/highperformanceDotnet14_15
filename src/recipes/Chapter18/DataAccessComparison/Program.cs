using System.Reflection;
using BenchmarkDotNet.Running;
using Dapper;

if (args is ["--tcp-workflows" or "--trace-tcp-workflows", string output])
{
    await TcpWorkflows.RunAsync(output, traceControls: args[0] == "--trace-tcp-workflows");
    return 0;
}

if (args is ["--verify"])
{
    await ChapterDb.PrintEnvironmentAsync();
    Console.WriteLine($"DAPPER {typeof(SqlMapper).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion}");
    await ReadPaths.VerifyAsync();
    await WritePaths.VerifyAsync();
    return 0;
}

var summaries = BenchmarkSwitcher.FromAssembly(typeof(PointReadBenchmarks).Assembly).Run(args).ToArray();
return summaries.Length == 0 || summaries.Any(summary =>
    summary.HasCriticalValidationErrors || summary.Reports.Length == 0 ||
    summary.Reports.Any(report => !report.Success)) ? 1 : 0;
