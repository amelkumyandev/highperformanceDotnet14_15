# High Performance .NET

Companion projects for *High Performance .NET: Recipes and Thoughts for .NET 10, 11, and C# 14, 15* by Armen Melkumyan.

Open `HighPerformanceDotNet.slnx` in your IDE or build it with the .NET 10 SDK.

```sh
dotnet build HighPerformanceDotNet.slnx -c Release
```

## Chapter 1. Decide What Performance Means for the System

The queueing model compares a client that submits after each completion with one that submits at fixed intervals. It calculates the outcomes of a deterministic model using simulated time.

```sh
dotnet run --project src/recipes/Chapter01/QueueModel -c Release
```
