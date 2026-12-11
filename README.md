# pathfinding

A* pathfinding on an eight-way Unity grid with an optional limit on turns. Try it in the [interactive sample scene](Assets/SampleScene.unity).

## Same map, two turn limits

![Two paths across the same three barriers. The blue route takes two turns around the barriers. The orange route takes six turns through the gaps.](docs/turn-limits.gif)

With two turns, the path goes around all three barriers. Six turns allow it to use the staggered gaps, shortening the route by 34% on this map.

| Turn limit | Path length (grid units) | Turns taken | Median search time (ms) |
| ---: | ---: | ---: | ---: |
| 2 | 28.00 | 2 | 2.67 |
| 6 | 18.49 | 6 | 1.68 |

Both runs use the same 19 × 15 grid and endpoints. Horizontal and vertical moves cost 1 grid unit, and diagonal moves cost √2. The first step establishes the heading. Each subsequent change of direction counts as one turn.

Timings cover `Pathfinder<int>.TryFindPath` on the prebuilt map. Each value is the median of 21 batches of 50 searches, averaged per search within each batch. Each limit received 30 warm-up searches, and the batches alternated which limit ran first. Measured on an AMD Ryzen 7 7735HS under Windows with Unity’s bundled Mono 6.13.0 runtime (x86), using an optimized build outside the Editor. [Map and benchmark source](docs/TurnLimitBenchmark.cs)

<details>
<summary>Run the benchmark from PowerShell</summary>

Run from the repository root. Set `$editorData` to your local Unity installation. The paths below match Unity 6000.3.19f1, which was used for these measurements.

```powershell
$editorData = 'C:\Program Files\Unity\Hub\Editor\6000.3.19f1\Editor\Data'
$mono = Join-Path $editorData 'MonoBleedingEdge\bin\mono.exe'
$compiler = Join-Path $editorData 'MonoBleedingEdge\lib\mono\msbuild\Current\bin\Roslyn\csc.exe'
$env:MONO_PATH = Join-Path $editorData 'Managed\UnityEngine'
$core = Join-Path $env:MONO_PATH 'UnityEngine.CoreModule.dll'
$facade = Join-Path $editorData 'MonoBleedingEdge\lib\mono\4.5\Facades\netstandard.dll'
$exe = Join-Path ([System.IO.Path]::GetTempPath()) 'TurnLimitBenchmark.exe'
$sources = (Get-ChildItem 'Assets\PathfindingAlgorithm\*.cs').FullName
& $mono $compiler -nologo -optimize+ "-out:$exe" "-r:$core" "-r:$facade" Assets/Graph.cs docs/TurnLimitBenchmark.cs @sources
if ($LASTEXITCODE -eq 0) { & $mono $exe }
```

</details>
