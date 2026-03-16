using Application.Services;

namespace Application.Tests;

public class HealthCheckServiceTests
{
    [Fact]
    public void GetCurrentStatus_ReturnsOkStatus()
    {
        var service = new HealthCheckService();

        var result = service.GetCurrentStatus();

        Assert.Equal("ok", result.Status);
    }
}
