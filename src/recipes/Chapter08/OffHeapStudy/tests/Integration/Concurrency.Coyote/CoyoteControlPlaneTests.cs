using Microsoft.Coyote;
using Microsoft.Coyote.Actors;
using Microsoft.Coyote.SystematicTesting;

namespace Concurrency.Coyote;

public sealed class CoyoteControlPlaneTests
{
    private const uint SmokeSchedules = 20;

    [Fact]
    public void ActiveToRetiringModel() => Run(
        ControlPlaneModels.ActiveToRetiring,
        0xA11CE001,
        nameof(ActiveToRetiringModel));

    [Fact]
    public void AcquireVsRetireModel() => Run(
        ControlPlaneModels.AcquireVsRetire,
        0xA11CE002,
        nameof(AcquireVsRetireModel));

    [Fact]
    public void RemoveVsReadModel() => Run(
        ControlPlaneModels.RemoveVsRead,
        0xA11CE003,
        nameof(RemoveVsReadModel));

    [Fact]
    public void ExpirationVsReplacementModel() => Run(
        ControlPlaneModels.ExpirationVsReplacement,
        0xA11CE004,
        nameof(ExpirationVsReplacementModel));

    [Fact]
    public void ShutdownVsOperationModel() => Run(
        ControlPlaneModels.ShutdownVsOperation,
        0xA11CE005,
        nameof(ShutdownVsOperationModel));

    [Fact]
    public void GenerationVsStaleReadModel() => Run(
        ControlPlaneModels.GenerationVsStaleRead,
        0xA11CE006,
        nameof(GenerationVsStaleReadModel));

    private static void Run(Action<IActorRuntime> model, uint seed, string modelName)
    {
        uint schedules = ReadScheduleCount();
        Configuration configuration = Configuration.Create()
            .WithTestingIterations(schedules)
            .WithMaxSchedulingSteps(200)
            .WithRandomGeneratorSeed(seed)
            .WithTelemetryEnabled(false);
        string? replayTracePath = Environment.GetEnvironmentVariable("COYOTE_REPLAY_TRACE");
        if (!string.IsNullOrWhiteSpace(replayTracePath))
        {
            configuration.WithTestingIterations(1)
                .WithReproducibleTrace(File.ReadAllText(replayTracePath));
        }

        TestingEngine engine = TestingEngine.Create(configuration, model);
        engine.Run();
        PersistReports(engine, modelName);
        engine.ThrowIfBugFound();

        TestReport report = engine.TestReport;
        Assert.Equal(0, report.NumOfFoundBugs);
        Assert.True(
            report.NumOfExploredFairPaths + report.NumOfExploredUnfairPaths > 0,
            "Coyote did not explore any schedules.");
    }

    private static uint ReadScheduleCount()
    {
        string? value = Environment.GetEnvironmentVariable("COYOTE_SCHEDULES_PER_MODEL");
        return value is null ? SmokeSchedules : uint.Parse(value, System.Globalization.CultureInfo.InvariantCulture);
    }

    private static void PersistReports(TestingEngine engine, string modelName)
    {
        string? outputDirectory = Environment.GetEnvironmentVariable("COYOTE_OUTPUT_DIRECTORY");
        if (string.IsNullOrWhiteSpace(outputDirectory))
        {
            return;
        }

        Directory.CreateDirectory(outputDirectory);
        _ = engine.TryEmitReports(outputDirectory, modelName, out _);
        if (engine.TestReport.NumOfFoundBugs == 0 || string.IsNullOrEmpty(engine.ReproducibleTrace))
        {
            return;
        }

        string tracePath = Path.Combine(outputDirectory, $"{modelName}.trace");
        File.WriteAllText(tracePath, engine.ReproducibleTrace);
        string replayCommand =
            $"Set COYOTE_REPLAY_TRACE to '{tracePath}', then run: dotnet test tests/Integration/Concurrency.Coyote/Concurrency.Coyote.csproj -c Release --filter FullyQualifiedName~{modelName}";
        File.WriteAllText(Path.Combine(outputDirectory, $"{modelName}.replay.txt"), replayCommand);
    }
}
