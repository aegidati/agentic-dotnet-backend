using Domain.Entities;

namespace Application.Contracts;

public interface IHealthCheckService
{
    HealthStatus GetCurrentStatus();
}
