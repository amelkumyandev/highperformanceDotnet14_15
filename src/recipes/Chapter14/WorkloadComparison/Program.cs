using System.Reflection;
using BenchmarkDotNet.Running;
using Microsoft.AspNetCore.Builder;

switch (args)
{
    case ["--verify"]:
        Console.WriteLine($"RUNTIME {Environment.Version} ASP.NET Core {typeof(WebApplication).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion}");
        await using (var work = await BatchWork.StartAsync())
            await ObservedRun.VerifyAsync(work);
        return 0;
    case ["--measure", string output]:
        await using (var work = await BatchWork.StartAsync())
            await ObservedRun.MeasureAsync(work, output);
        return 0;
    case ["--serve"]:
        await using (var server = await BatchWork.ServeAsync())
        {
            Console.WriteLine($"READY {server.Urls.Single()}");
            Console.ReadLine();
            await server.StopAsync();
        }
        return 0;
    case ["--load-sweep", string address, string output, string pacerMask, string workloadMask, string serverPid]:
        await LoadSweep.RunAsync(new Uri(address), output, long.Parse(pacerMask), long.Parse(workloadMask), int.Parse(serverPid));
        return 0;
    case ["--pace", string pipe, string affinity]:
        ArrivalPacer.Run(pipe, long.Parse(affinity));
        return 0;
}

var summaries = BenchmarkSwitcher.FromAssembly(typeof(IoBenchmarks).Assembly).Run(args).ToArray();
return summaries.Length == 0 || summaries.Any(summary =>
    summary.HasCriticalValidationErrors || summary.Reports.Length == 0 ||
    summary.Reports.Any(report => !report.Success)) ? 1 : 0;
