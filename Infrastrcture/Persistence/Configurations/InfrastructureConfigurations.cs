using Infrastrcture.Repos;
using Microsoft.Extensions.DependencyInjection;

public static class InfrastructureConfigurations
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddUserRepsitory();

        return services;
    }
}