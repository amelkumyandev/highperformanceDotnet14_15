```

BenchmarkDotNet v0.16.0-preview.1, Windows 11 (10.0.26300.9974)
Intel Core Ultra 7 255H 2.00GHz, 1 CPU, 16 logical and 16 physical cores
Memory: 30.92 GB Total, 8.52 GB Available
.NET SDK 11.0.100
  [Host] : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v3
  PgoOff : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v3
  PgoOn  : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v3

IterationCount=10  IterationTime=100ms  LaunchCount=3  
WarmupCount=4  

```
| Method        | Job    | EnvironmentVariables                                                                                                | Mix   | Mean       | Error     | StdDev    | Median     | Ratio | RatioSD | Allocated | Alloc Ratio |
|-------------- |------- |-------------------------------------------------------------------------------------------------------------------- |------ |-----------:|----------:|----------:|-----------:|------:|--------:|----------:|------------:|
| **DispatchBatch** | **PgoOff** | **DOTNET_TieredCompilation=1,DOTNET_TC_QuickJit=1,DOTNET_TC_QuickJitForLoops=1,DOTNET_ReadyToRun=0,DOTNET_TieredPGO=0** | **Mono**  | **2,293.9 ns** | **559.29 ns** | **837.12 ns** | **2,161.4 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| DispatchBatch | PgoOn  | DOTNET_TieredCompilation=1,DOTNET_TC_QuickJit=1,DOTNET_TC_QuickJitForLoops=1,DOTNET_ReadyToRun=0,DOTNET_TieredPGO=1 | Mono  |   738.1 ns |  70.87 ns | 101.65 ns |   746.7 ns |  0.37 |    0.14 |         - |          NA |
|               |        |                                                                                                                     |       |            |           |           |            |       |         |           |             |
| **DispatchBatch** | **PgoOff** | **DOTNET_TieredCompilation=1,DOTNET_TC_QuickJit=1,DOTNET_TC_QuickJitForLoops=1,DOTNET_ReadyToRun=0,DOTNET_TieredPGO=0** | **Mixed** | **1,676.5 ns** |  **47.63 ns** |  **68.31 ns** | **1,692.7 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| DispatchBatch | PgoOn  | DOTNET_TieredCompilation=1,DOTNET_TC_QuickJit=1,DOTNET_TC_QuickJitForLoops=1,DOTNET_ReadyToRun=0,DOTNET_TieredPGO=1 | Mixed |   687.8 ns |  40.44 ns |  59.28 ns |   648.8 ns |  0.41 |    0.04 |         - |          NA |
