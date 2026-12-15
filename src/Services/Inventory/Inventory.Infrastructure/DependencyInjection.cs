
using Inventory.Application.Interfaces;
using Inventory.Infrastructure.Persistence;
using Inventory.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Inventory.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<InventoryDbContext>(
            options =>
            {
                options.UseSqlServer(
                    connectionString,
                    sqlOptions =>
                    {
                        sqlOptions.CommandTimeout(30);
                    });
            });

        services.AddScoped<
            IStockRepository,
            StockRepository>();

        services.AddScoped<
            IReservationRepository,
            ReservationRepository>();

        services.AddScoped<IUnitOfWork>(provider =>
            provider.GetRequiredService<
                InventoryDbContext>());

        return services;
    }
}