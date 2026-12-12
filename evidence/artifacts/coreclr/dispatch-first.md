```

BenchmarkDotNet v0.16.0-preview.1, Windows 11 (10.0.26300.9974)
Intel Core Ultra 7 255H 2.00GHz, 1 CPU, 16 logical and 16 physical cores
Memory: 30.92 GB Total, 8.81 GB Available
.NET SDK 11.0.100
  [Host] : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v3
  PgoOff : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v3
  PgoOn  : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v3

IterationCount=10  IterationTime=100ms  LaunchCount=3  
WarmupCount=4  

```
| Method        | Job    | EnvironmentVariables                                                                                                | Mix   | Mean       | Error     | StdDev    | Median     | Ratio | RatioSD | Allocated | Alloc Ratio |
|-------------- |------- |-------------------------------------------------------------------------------------------------------------------- |------ |-----------:|----------:|----------:|-----------:|------:|--------:|----------:|------------:|
| **DispatchBatch** | **PgoOff** | **DOTNET_TieredCompilation=1,DOTNET_TC_QuickJit=1,DOTNET_TC_QuickJitForLoops=1,DOTNET_ReadyToRun=0,DOTNET_TieredPGO=0** | **Mono**  | **1,246.4 ns** | **127.79 ns** | **183.28 ns** | **1,228.4 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| DispatchBatch | PgoOn  | DOTNET_TieredCompilation=1,DOTNET_TC_QuickJit=1,DOTNET_TC_QuickJitForLoops=1,DOTNET_ReadyToRun=0,DOTNET_TieredPGO=1 | Mono  |   411.5 ns |   6.75 ns |   9.68 ns |   410.1 ns |  0.34 |    0.05 |         - |          NA |
|               |        |                                                                                                                     |       |            |           |           |            |       |         |           |             |
| **DispatchBatch** | **PgoOff** | **DOTNET_TieredCompilation=1,DOTNET_TC_QuickJit=1,DOTNET_TC_QuickJitForLoops=1,DOTNET_ReadyToRun=0,DOTNET_TieredPGO=0** | **Mixed** | **1,322.8 ns** |  **21.13 ns** |  **29.62 ns** | **1,309.4 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| DispatchBatch | PgoOn  | DOTNET_TieredCompilation=1,DOTNET_TC_QuickJit=1,DOTNET_TC_QuickJitForLoops=1,DOTNET_ReadyToRun=0,DOTNET_TieredPGO=1 | Mixed |   791.1 ns | 115.34 ns | 172.64 ns |   693.4 ns |  0.60 |    0.13 |         - |          NA |
