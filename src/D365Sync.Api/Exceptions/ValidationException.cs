using Microsoft.AspNetCore.Http;

namespace D365Sync.Api.Exceptions;

public sealed class ValidationException : AppException
{
    public ValidationException(string message) : base(message, StatusCodes.Status400BadRequest)
    {
    }
}
