using Api.Controllers;
using Application.Contracts;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Api.Tests;

public class HealthControllerTests
{
    [Fact]
    public void Get_ReturnsOkWithStatusPayload()
    {
        var controller = new HealthController(new FakeHealthCheckService());

        var response = controller.Get();

        var okResult = Assert.IsType<OkObjectResult>(response);
        var payload = okResult.Value;
        Assert.NotNull(payload);

        var statusProperty = payload.GetType().GetProperty("status");
        Assert.NotNull(statusProperty);
        Assert.Equal("ok", statusProperty!.GetValue(payload));
    }

    private sealed class FakeHealthCheckService : IHealthCheckService
    {
        public HealthStatus GetCurrentStatus() => new() { Status = "ok" };
    }
}
