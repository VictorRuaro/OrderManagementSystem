
using Inventory.Application.Exceptions;
using Inventory.Application.Interfaces;
using Inventory.Domain.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace Inventory.Infrastructure.Persistence;

public sealed class InventoryDbContext(
    DbContextOptions<InventoryDbContext> options)
    : DbContext(options), IUnitOfWork
{
    public DbSet<StockItem> StockItems =>
        Set<StockItem>();

    public DbSet<Reservation> Reservations =>
        Set<Reservation>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(InventoryDbContext).Assembly);
    }

    public override async Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await base.SaveChangesAsync(
                cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            throw new PersistenceConflictException(
                "El inventario fue modificado concurrentemente. " +
                "Consulta el estado actual e intenta nuevamente.",
                exception);
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is SqlException sql &&
                  sql.Number is 2601 or 2627 or 547)
        {
            throw new PersistenceConflictException(
                "La operación entra en conflicto " +
                "con los datos existentes.",
                exception);
        }
    }
}
