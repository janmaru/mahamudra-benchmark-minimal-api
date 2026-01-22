using System.Net.Http.Json;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using Microsoft.AspNetCore.Mvc.Testing;

namespace MinimalApiVsControllers;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[RankColumn]
public class ApiComparison
{
    private WebApplicationFactory<Program> _factory = null!;
    private HttpClient _client = null!;

    [GlobalSetup]
    public void Setup()
    {
        _factory = new WebApplicationFactory<Program>();
        _client = _factory.CreateClient();
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    // Simple string response benchmarks
    [Benchmark(Baseline = true)]
    public async Task<string> MinimalApi_String()
    {
        return await _client.GetStringAsync("/minapi");
    }

    [Benchmark]
    public async Task<string> Controller_String()
    {
        return await _client.GetStringAsync("/mvc");
    }

    // JSON GET response benchmarks
    [Benchmark]
    public async Task<ResponseDto?> MinimalApi_JsonGet()
    {
        return await _client.GetFromJsonAsync<ResponseDto>("/minapi/json");
    }

    [Benchmark]
    public async Task<ResponseDto?> Controller_JsonGet()
    {
        return await _client.GetFromJsonAsync<ResponseDto>("/mvc/json");
    }

    // JSON POST with serialization/deserialization benchmarks
    [Benchmark]
    public async Task<ResponseDto?> MinimalApi_JsonPost()
    {
        var response = await _client.PostAsJsonAsync("/minapi/json", new RequestDto("Test", 21));
        return await response.Content.ReadFromJsonAsync<ResponseDto>();
    }

    [Benchmark]
    public async Task<ResponseDto?> Controller_JsonPost()
    {
        var response = await _client.PostAsJsonAsync("/mvc/json", new RequestDto("Test", 21));
        return await response.Content.ReadFromJsonAsync<ResponseDto>();
    }
}
