using Api.Commons;
using Application;
using Infrastructure.Persistence;

namespace Api;

public static class DependencyInjection
{
    public static void RegisterDependencyInjection(this IServiceCollection services, IConfiguration configuration)
    {
        services.RegisterPersistence(configuration);
        services.RegisterApplication();

        services.AddSwagger();
    }
}
