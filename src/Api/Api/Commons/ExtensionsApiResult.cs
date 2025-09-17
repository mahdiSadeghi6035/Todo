using Application.Commons.Responses;
using Microsoft.AspNetCore.Mvc;

namespace Application.Commons.Api;

public static class ExtensionsApiResult
{
    public static IActionResult ToResult(this ResponsePattern responsePattern)
    {
        return responsePattern.StatusCode switch
        {
            StatusCodes.Status200OK => new OkObjectResult(responsePattern),
            StatusCodes.Status400BadRequest => new BadRequestObjectResult(responsePattern),
            StatusCodes.Status422UnprocessableEntity => new UnprocessableEntityObjectResult(responsePattern),
            StatusCodes.Status401Unauthorized => new ObjectResult(responsePattern) { StatusCode = StatusCodes.Status401Unauthorized },
            StatusCodes.Status403Forbidden => new ObjectResult(responsePattern) { StatusCode = StatusCodes.Status403Forbidden },
            StatusCodes.Status500InternalServerError => new ObjectResult(responsePattern) { StatusCode = StatusCodes.Status500InternalServerError },
            StatusCodes.Status404NotFound => new NotFoundObjectResult(responsePattern),
            _ => throw new ArgumentException("Unsupported status code.")
        };
    }
}
