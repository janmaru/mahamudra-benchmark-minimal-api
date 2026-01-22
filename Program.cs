using BenchmarkDotNet.Running;
using MinimalApiVsControllers;

// Run benchmarks when executed with --benchmark argument
if (args.Contains("--benchmark"))
{
    BenchmarkRunner.Run<ApiComparison>();
    return;
}

// Normal web application startup
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();

var app = builder.Build();

app.MapMinimalApiEndpoints();
app.MapControllers();

app.Run();

public partial class Program { }
