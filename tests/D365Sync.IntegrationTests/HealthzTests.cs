using System.Net;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;

namespace D365Sync.IntegrationTests;

public class HealthzTests
{
    [Fact]
    public async Task Healthz_returns_200()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/healthz");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Versioned_admin_ping_resolves_under_api_v1()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/v1/admin/ping");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
