# Minimal API vs MVC Controllers Benchmark

A performance comparison between ASP.NET Core Minimal APIs and traditional MVC Controllers.

## Overview

This project benchmarks the performance differences between two approaches in ASP.NET Core:
- **Minimal APIs** - Lightweight, code-focused endpoints
- **MVC Controllers** - Traditional controller-based endpoints

## Benchmark Scenarios

| Scenario | Description |
|----------|-------------|
| String | Simple string response |
| JsonGet | GET request returning JSON |
| JsonPost | POST request with JSON body and response |

## Results

```
BenchmarkDotNet v0.13.12, Windows 11 (10.0.26200.7623)
13th Gen Intel Core i5-1335U, 1 CPU, 12 logical and 10 physical cores
.NET SDK 10.0.102
  [Host]     : .NET 8.0.23 (8.0.2325.60607), X64 RyuJIT AVX2
  DefaultJob : .NET 8.0.23 (8.0.2325.60607), X64 RyuJIT AVX2
```

| Method              | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Rank | Allocated | Alloc Ratio |
|-------------------- |----------:|----------:|----------:|----------:|------:|--------:|-----:|----------:|------------:|
| MinimalApi_String   |  80.10 us | 12.389 us | 36.529 us |  58.91 us |  1.00 |    0.00 |    1 |  12.81 KB |        1.00 |
| MinimalApi_JsonGet  |  93.49 us |  1.769 us |  1.655 us |  93.36 us |  0.73 |    0.04 |    2 |  14.71 KB |        1.15 |
| Controller_JsonGet  | 115.37 us |  2.084 us |  3.306 us | 115.70 us |  1.03 |    0.43 |    3 |  20.04 KB |        1.56 |
| Controller_String   | 115.48 us |  2.291 us |  2.897 us | 116.25 us |  0.87 |    0.08 |    3 |  18.36 KB |        1.43 |
| Controller_JsonPost | 124.97 us |  2.476 us |  3.782 us | 124.69 us |  1.04 |    0.39 |    4 |  26.11 KB |        2.04 |
| MinimalApi_JsonPost | 196.59 us | 23.153 us | 68.266 us | 227.03 us |  2.84 |    1.37 |    5 |  18.31 KB |        1.43 |

### Key Findings

- **Minimal APIs are faster** for simple string responses (~30% faster than controllers)
- **Lower memory allocation** with Minimal APIs (12.81 KB vs 18.36 KB for string endpoints)
- **JSON GET requests** show Minimal APIs with ~20% better performance
- **JSON POST** results show high variance - further investigation recommended

## Running the Benchmarks

```bash
dotnet run -c Release -- --benchmark
```

## Running the Application

```bash
dotnet run
```

### Endpoints

| Type | Endpoint | Method |
|------|----------|--------|
| Minimal API | `/minapi` | GET |
| Minimal API | `/minapi/json` | GET |
| Minimal API | `/minapi/json` | POST |
| Controller | `/mvc` | GET |
| Controller | `/mvc/json` | GET |
| Controller | `/mvc/json` | POST |

## Requirements

- .NET 8.0 SDK
- BenchmarkDotNet 0.13.12
