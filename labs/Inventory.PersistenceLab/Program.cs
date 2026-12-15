
using Inventory.Application.Exceptions;
using Inventory.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

Console.Write("ProductId de pruebas: ");

if (!Guid.TryParse(Console.ReadLine(), out var productId))
{
    return;
}

var options =
    new DbContextOptionsBuilder<InventoryDbContext>()
        .UseSqlServer(
            "Server=localhost;Database=InventoryDb;" +
            "Trusted_Connection=True;" +
            "TrustServerCertificate=True;")
        .Options;

await using var contextA =
    new InventoryDbContext(options);

await using var contextB =
    new InventoryDbContext(options);

var stockA = await contextA.StockItems
    .SingleAsync(x => x.ProductId == productId);

var stockB = await contextB.StockItems
    .SingleAsync(x => x.ProductId == productId);

if (stockA.OnHandQuantity != 10 ||
    stockA.ReservedQuantity != 0 ||
    stockB.OnHandQuantity != 10 ||
    stockB.ReservedQuantity != 0)
{
    Console.WriteLine(
        "Se requieren 10 unidades sin reservas.");

    return;
}

var reservationA = stockA.Reserve(
    Guid.NewGuid(),
    Guid.NewGuid(),
    7);

var reservationB = stockB.Reserve(
    Guid.NewGuid(),
    Guid.NewGuid(),
    6);

contextA.Reservations.Add(reservationA);
contextB.Reservations.Add(reservationB);

await contextA.SaveChangesAsync();

Console.WriteLine("A: reserva persistida.");

try
{
    await contextB.SaveChangesAsync();

    Console.WriteLine(
        "ERROR: se esperaba un conflicto.");
}
catch (PersistenceConflictException exception)
{
    Console.WriteLine(
        $"B: conflicto detectado: {exception.Message}");
}

await using var verificationContext =
    new InventoryDbContext(options);

var finalStock = await verificationContext.StockItems
    .AsNoTracking()
    .SingleAsync(x => x.ProductId == productId);

var reservationBExists =
    await verificationContext.Reservations
        .AnyAsync(x => x.Id == reservationB.Id);

Console.WriteLine(
    $"Reservadas: {finalStock.ReservedQuantity}");

Console.WriteLine(
    $"Disponibles: {finalStock.AvailableQuantity}");

Console.WriteLine(
    $"Reserva B persistida: {reservationBExists}");

var passed =
    finalStock.ReservedQuantity == 7 &&
    finalStock.AvailableQuantity == 3 &&
    !reservationBExists;

Console.WriteLine(passed
    ? "PRUEBA APROBADA."
    : "PRUEBA FALLIDA.");
