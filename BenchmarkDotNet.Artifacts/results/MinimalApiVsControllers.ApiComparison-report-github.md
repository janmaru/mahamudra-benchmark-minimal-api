```

BenchmarkDotNet v0.13.12, Windows 11 (10.0.26200.7623)
13th Gen Intel Core i5-1335U, 1 CPU, 12 logical and 10 physical cores
.NET SDK 10.0.102
  [Host]     : .NET 8.0.23 (8.0.2325.60607), X64 RyuJIT AVX2
  DefaultJob : .NET 8.0.23 (8.0.2325.60607), X64 RyuJIT AVX2


```
| Method              | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Rank | Allocated | Alloc Ratio |
|-------------------- |----------:|----------:|----------:|----------:|------:|--------:|-----:|----------:|------------:|
| MinimalApi_String   |  80.10 μs | 12.389 μs | 36.529 μs |  58.91 μs |  1.00 |    0.00 |    1 |  12.81 KB |        1.00 |
| MinimalApi_JsonGet  |  93.49 μs |  1.769 μs |  1.655 μs |  93.36 μs |  0.73 |    0.04 |    2 |  14.71 KB |        1.15 |
| Controller_JsonGet  | 115.37 μs |  2.084 μs |  3.306 μs | 115.70 μs |  1.03 |    0.43 |    3 |  20.04 KB |        1.56 |
| Controller_String   | 115.48 μs |  2.291 μs |  2.897 μs | 116.25 μs |  0.87 |    0.08 |    3 |  18.36 KB |        1.43 |
| Controller_JsonPost | 124.97 μs |  2.476 μs |  3.782 μs | 124.69 μs |  1.04 |    0.39 |    4 |  26.11 KB |        2.04 |
| MinimalApi_JsonPost | 196.59 μs | 23.153 μs | 68.266 μs | 227.03 μs |  2.84 |    1.37 |    5 |  18.31 KB |        1.43 |
