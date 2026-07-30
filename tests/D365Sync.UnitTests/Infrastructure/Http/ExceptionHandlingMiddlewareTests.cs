using System.Text.Json;
using D365Sync.Api.Exceptions;
using D365Sync.Api.Infrastructure.Http;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;

namespace D365Sync.UnitTests.Infrastructure.Http;

public class ExceptionHandlingMiddlewareTests
{
    private sealed class OtherAppException : AppException
    {
        public OtherAppException(string message) : base(message, StatusCodes.Status409Conflict)
        {
        }
    }

    [Fact]
    public async Task ValidationException_maps_to_400_problem()
    {
        var (statusCode, problem) = await InvokeAsync(_ => throw new ValidationException("bad input"));

        statusCode.Should().Be(StatusCodes.Status400BadRequest);
        problem!.Status.Should().Be(StatusCodes.Status400BadRequest);
        problem.Detail.Should().Be("bad input");
    }

    [Fact]
    public async Task ModelNotFoundException_maps_to_404_problem()
    {
        var (statusCode, problem) = await InvokeAsync(_ => throw new ModelNotFoundException("not found"));

        statusCode.Should().Be(StatusCodes.Status404NotFound);
        problem!.Status.Should().Be(StatusCodes.Status404NotFound);
        problem.Detail.Should().Be("not found");
    }

    [Fact]
    public async Task Generic_AppException_maps_to_its_own_status()
    {
        var (statusCode, problem) = await InvokeAsync(_ => throw new OtherAppException("conflict"));

        statusCode.Should().Be(StatusCodes.Status409Conflict);
        problem!.Status.Should().Be(StatusCodes.Status409Conflict);
        problem.Detail.Should().Be("conflict");
    }

    [Fact]
    public async Task Unknown_exception_maps_to_500_with_no_leaked_detail()
    {
        var (statusCode, problem) = await InvokeAsync(_ => throw new InvalidOperationException("secret internal detail"));

        statusCode.Should().Be(StatusCodes.Status500InternalServerError);
        problem!.Status.Should().Be(StatusCodes.Status500InternalServerError);
        problem.Detail.Should().NotContain("secret internal detail");
    }

    private static async Task<(int StatusCode, ProblemDetails? Problem)> InvokeAsync(RequestDelegate next)
    {
        var middleware = new ExceptionHandlingMiddleware(next, NullLogger<ExceptionHandlingMiddleware>.Instance);
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();

        await middleware.InvokeAsync(context);

        context.Response.Body.Seek(0, SeekOrigin.Begin);
        var problem = await JsonSerializer.DeserializeAsync<ProblemDetails>(context.Response.Body, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        return (context.Response.StatusCode, problem);
    }
}
