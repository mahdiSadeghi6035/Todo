using Application.Contracts.Persistence.Repositories;
using Infrastructure.Persistence.Context;
using Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Persistence;

public static class DependencyInjection
{
    public static void RegisterPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        string? connectionString = configuration.GetConnectionString("Default");
        services.AddDbContext<TodoDbContext>(db => db.UseSqlServer(connectionString));

        var getContext = services.BuildServiceProvider().GetService<TodoDbContext>();
        new InitialDatabase(getContext).Initial();

        services.AddScoped<ITodoItemRepository, TodoItemRepository>();
    }
}
