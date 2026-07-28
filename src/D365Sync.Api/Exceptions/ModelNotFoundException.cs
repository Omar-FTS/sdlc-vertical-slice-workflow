using Microsoft.AspNetCore.Http;

namespace D365Sync.Api.Exceptions;

public sealed class ModelNotFoundException : AppException
{
    public ModelNotFoundException(string message) : base(message, StatusCodes.Status404NotFound)
    {
    }
}
