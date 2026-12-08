# High Performance .NET

Companion projects for *High Performance .NET: Recipes and Thoughts for .NET 10, 11, and C# 14, 15* by Armen Melkumyan.

Open `HighPerformanceDotNet.slnx` in your IDE or build it with the .NET 10 SDK.

```sh
dotnet build HighPerformanceDotNet.slnx -c Release
```

## Chapter 1. Decide What Performance Means for the System

The operating budget exercise evaluates goodput, deadline compliance, and CPU headroom using an illustrative service window.

```sh
dotnet run --project src/recipes/Chapter01/OperatingBudget -c Release
```

The queueing model compares a client that submits after each completion with one that submits at fixed intervals. It uses simulated time and reports how much work finishes by the cutoff and how long requests take after the queue drains.

```sh
dotnet run --project src/recipes/Chapter01/QueueModel -c Release
```

Change the fixed arrival interval from 10 to 15 milliseconds in `QueueModel/Program.cs` and rerun the model to see what happens when arrivals match the worker’s capacity.

The projects target `net10.0` by default. To reproduce the .NET 11 check, use the .NET 11 SDK and change the target framework in copies of the two project files to `net11.0`. The examples use the default C# version for each target. [Microsoft’s C# language versioning guide](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-versioning).
