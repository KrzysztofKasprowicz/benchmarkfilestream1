```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.22631.6345/23H2/2023Update/SunValley3)
Intel Xeon W-11955M CPU 2.60GHz (Max: 2.61GHz), 1 CPU, 16 logical and 8 physical cores
.NET SDK 10.0.101
  [Host]     : .NET 10.0.1 (10.0.1, 10.0.125.57005), X64 RyuJIT x86-64-v4
  DefaultJob : .NET 10.0.1 (10.0.1, 10.0.125.57005), X64 RyuJIT x86-64-v4


```
| Method                                          | Mean     | Error    | StdDev   | Gen0     | Completed Work Items | Lock Contentions | Gen1     | Gen2     | Allocated |
|------------------------------------------------ |---------:|---------:|---------:|---------:|---------------------:|-----------------:|---------:|---------:|----------:|
| &#39;Open stream, check size, read data&#39;            | 593.4 μs |  7.33 μs |  6.49 μs | 333.0078 |                    - |                - | 333.0078 | 333.0078 |      1 MB |
| &#39;Open, check size, close, then reopen and read&#39; | 729.3 μs | 12.47 μs | 12.25 μs | 333.0078 |                    - |                - | 333.0078 | 333.0078 |      1 MB |
