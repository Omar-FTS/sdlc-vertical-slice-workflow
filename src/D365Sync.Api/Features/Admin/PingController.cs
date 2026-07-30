using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace D365Sync.Api.Features.Admin;

[ApiController]
[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}/admin/ping")]
public sealed class PingController : ControllerBase
{
    [HttpGet]
    public IActionResult Handle() => Ok(new { status = "ok" });
}
