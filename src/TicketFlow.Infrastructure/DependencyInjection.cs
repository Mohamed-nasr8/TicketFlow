using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TicketFlow.Application.Abstractions;
using TicketFlow.Infrastructure.Persistence;

namespace TicketFlow.Infrastructure;

public static class DependencyInjection
{
    public const string ConnectionStringName = "TicketFlow";

    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        var connectionString = configuration.GetConnectionString(ConnectionStringName)
            ?? throw new InvalidOperationException(
                $"Connection string '{ConnectionStringName}' is missing.");

        services.AddDbContext<TicketFlowDbContext>(options => options.UseSqlite(connectionString));
        services.AddScoped<ITicketRepository, TicketRepository>();
        services.AddScoped<ITicketQueries, TicketQueries>();

        return services;
    }

    public static async Task ApplyDatabaseMigrationsAsync(this IServiceProvider services)
    {
        ArgumentNullException.ThrowIfNull(services);

        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TicketFlowDbContext>();
        await context.Database.MigrateAsync();
    }
}
