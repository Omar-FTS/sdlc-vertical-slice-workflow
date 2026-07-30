using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace D365Sync.Api.Infrastructure.Http;

public static class ProblemModelStateResponseFactory
{
    public static IActionResult Create(ActionContext context)
    {
        var problem = new ValidationProblemDetails(context.ModelState)
        {
            Type = "https://httpstatuses.io/400",
            Title = "Bad Request",
            Status = StatusCodes.Status400BadRequest,
        };

        return new BadRequestObjectResult(problem)
        {
            ContentTypes = { "application/problem+json" },
        };
    }
}
