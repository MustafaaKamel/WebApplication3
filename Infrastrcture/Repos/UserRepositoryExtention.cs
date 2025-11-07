using Microsoft.Extensions.DependencyInjection;

namespace Infrastrcture.Repos;

internal static class UserRepositoryExtention
{
    public static IServiceCollection AddUserRepsitory(this IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserRepository>();

        return services;
    }
}
