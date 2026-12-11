# Read a Performance Artifact

Use the Windows x64 .NET 11 toolchain from [Reproduce a Result](REPRODUCE.md#install-and-pin-the-toolchain). The worked captures used SDK 11.0.100, C# 15, and .NET 11.0.0 build 11.0.26.53018. Their IDs below are the first twelve hexadecimal digits of each raw file's SHA-256. A new collection gets its own ID. Keep raw captures local and use the exact input file when you compare two interpretations of one capture. [Microsoft's dump guidance](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/dumps)

| Book exhibit | Input | Capture ID |
| --- | --- | --- |
| Figure B-1 | `ceiling64.nettrace` | `09306018e8ab` |
| Figure B-2 | `sample.dmp`, KeepLatest32 | `a395e58c2400` |
| Figures B-3 and B-4 and Listing B-6 | `request.nettrace`, rebuild with spans | `d5a75a6f55a1` |
| Figure B-3 stack export | `request.speedscope.json` | `233adcd18a34` |

## Read the GC timeline

Build the Chapter 8 example with the pinned SDK and use the output DLL below. The reader pairs `GCSuspendEEStart` and `GCRestartEEStop` inside the workload's markers. The CSV puts each start and end on that phase's elapsed-time axis in milliseconds. The worked Burst had 10 GC starts and 11 paired windows. [Microsoft's GC event reference](https://learn.microsoft.com/en-us/dotnet/framework/performance/garbage-collection-etw-events)

```powershell
$gc = 'src/recipes/Chapter08/MemoryPressureLab/bin/Release/net11.0/MemoryPressureLab.dll'
dotnet exec --fx-version 11.0.0 $gc --read-trace ceiling64.nettrace
dotnet exec --fx-version 11.0.0 $gc --read-trace ceiling64.nettrace --timeline > windows.csv
```

To repeat the capture, use the `--ceiling` worker with `System.GC.HeapHardLimit` set to the decimal value `67108864` in its runtime configuration. The capture records `Microsoft-Windows-DotNETRuntime:0x1:5,Chapter08-Memory:0xFFFFFFFFFFFFFFFF:4`. The separate matched Server Gen 2 experiment in Chapter 8 uses its own settings and traces. [GC runtime configuration](https://learn.microsoft.com/en-us/dotnet/core/runtime-config/garbage-collector)

## Read the request trace and stack export

Use the Chapter 20 example built in Release and dotnet-trace 10.0.750501. The worked capture ran `--exercise rebuild spans` using the `gc-verbose,dotnet-sampled-thread-time` profiles and `Chapter20-Regression:0x1:4` provider. `--verify-trace` verifies the parent chains before the span times are used. The stack report ranks sampled frames. Figure B-3 takes the subtree rooted at `LookupService.BuildIndex` from the weighted Speedscope stacks and groups identical frame paths across threads. [Microsoft's dotnet-trace reference](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/dotnet-trace)

```powershell
$app = 'src/recipes/Chapter20/RegressionBenchmarks/bin/Release/net11.0/RegressionBenchmarks.dll'
dotnet exec --fx-version 11.0.0 $app --verify-trace request.nettrace
dotnet-trace report request.nettrace topN --inclusive -n 30
dotnet-trace convert request.nettrace --format Speedscope --output request-read.nettrace
```

The request trace recorded 8,863 allocation ticks attributed to the dictionary entry-array type. That is a count of samples over a recording window. SOS reported 32 exact `OwnedReply` objects at 1,024 shallow bytes in the separate heap capture. The filtered SOS total also includes matching dictionary types. A root path shows reachability for a selected array. Calculate retained graph size separately by following references and accounting for shared objects. [Microsoft's dotnet-dump and SOS reference](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/dotnet-dump)

## Match SQL operator counters

Run the [Chapter 18 SQL plan replay](README.md#chapter-18-measure-data-access-where-it-executes) against its LocalDB fixture. In each plan, find the `OrderLines` operator and read `EstimateRows`, `ActualRows` and `ActualExecutions` at that operator. The two worked operators each estimated and returned 1,536 rows in one execution. Their access paths and page reads differ. [Microsoft's actual execution plan guide](https://learn.microsoft.com/en-us/sql/relational-databases/performance/display-an-actual-execution-plan?view=sql-server-ver17)
