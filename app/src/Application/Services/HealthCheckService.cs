using Application.Contracts;
using Domain.Entities;

namespace Application.Services;

public sealed class HealthCheckService : IHealthCheckService
{
    public HealthStatus GetCurrentStatus() => new();
}
