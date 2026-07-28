using Microsoft.AspNetCore.Http;

namespace D365Sync.Api.Infrastructure.Identity;

public interface ICurrentUserAccessor
{
    Guid? UserId { get; }
}

public sealed class CurrentUserAccessor : ICurrentUserAccessor
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserAccessor(IHttpContextAccessor httpContextAccessor)
        => _httpContextAccessor = httpContextAccessor;

    public Guid? UserId
    {
        get
        {
            var claim = _httpContextAccessor.HttpContext?.User.FindFirst("oid")?.Value;
            return Guid.TryParse(claim, out var id) ? id : null;
        }
    }
}
