using Microsoft.Extensions.DependencyInjection;
using WebApplication3.Application.Converters;

namespace Application.Extentions;

public static class AddDependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddUserService();

        return services;
    }
}