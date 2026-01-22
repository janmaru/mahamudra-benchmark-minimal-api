using Microsoft.AspNetCore.Mvc;

namespace MinimalApiVsControllers;

public static class MinimalApiEndpoints
{
    public static void MapMinimalApiEndpoints(this WebApplication app)
    {
        app.MapGet("/minapi", () => "Minimal API endpoint");

        app.MapGet("/minapi/json", () => Results.Ok(new ResponseDto("Minimal API", 42)));

        app.MapPost("/minapi/json", (RequestDto request) =>
            Results.Ok(new ResponseDto(request.Name, request.Value * 2)));
    }
}

[ApiController]
[Route("[controller]")]
public class MvcController : ControllerBase
{
    [HttpGet]
    public string Get() => "Controller endpoint";

    [HttpGet("json")]
    public ActionResult<ResponseDto> GetJson() => Ok(new ResponseDto("Controller", 42));

    [HttpPost("json")]
    public ActionResult<ResponseDto> PostJson([FromBody] RequestDto request) =>
        Ok(new ResponseDto(request.Name, request.Value * 2));
}

public record RequestDto(string Name, int Value);
public record ResponseDto(string Message, int Result);
