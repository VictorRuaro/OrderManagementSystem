
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

using var client = new HttpClient
{
    BaseAddress = new Uri("http://localhost:5102"),
    Timeout = TimeSpan.FromSeconds(30)
};

Console.Write("ProductId con 10 unidades disponibles: ");

if (!Guid.TryParse(Console.ReadLine(), out var productId))
{
    Console.WriteLine("ProductId inválido.");
    return;
}

var initialStock = await client.GetFromJsonAsync<StockResponse>(
    $"/api/stocks/{productId}");

if (initialStock is null ||
    initialStock.OnHandQuantity != 10 ||
    initialStock.ReservedQuantity != 0)
{
    Console.WriteLine(
        "El laboratorio requiere exactamente 10 unidades " +
        "físicas y ninguna reserva.");

    return;
}

var requestA = new ReserveRequest(
    Guid.NewGuid(),
    productId,
    Guid.NewGuid(),
    7);

var requestB = new ReserveRequest(
    Guid.NewGuid(),
    productId,
    Guid.NewGuid(),
    6);

var gate = new TaskCompletionSource<bool>(
    TaskCreationOptions.RunContinuationsAsynchronously);

var taskA = SendAsync("A", requestA);
var taskB = SendAsync("B", requestB);

gate.SetResult(true);

var results = await Task.WhenAll(taskA, taskB);

var finalStock = await client.GetFromJsonAsync<StockResponse>(
    $"/api/stocks/{productId}");

Console.WriteLine();
Console.WriteLine("Estado final:");

Console.WriteLine(JsonSerializer.Serialize(
    finalStock,
    new JsonSerializerOptions
    {
        WriteIndented = true
    }));

var accepted = results.Count(result =>
    result == HttpStatusCode.Created);

var conflicts = results.Count(result =>
    result == HttpStatusCode.Conflict);

var passed =
    accepted == 1 &&
    conflicts == 1 &&
    finalStock is not null &&
    finalStock.OnHandQuantity == 10 &&
    finalStock.ReservedQuantity is 6 or 7 &&
    finalStock.AvailableQuantity ==
        finalStock.OnHandQuantity -
        finalStock.ReservedQuantity;

Console.WriteLine(passed
    ? "PRUEBA APROBADA: no hubo sobreventa."
    : "PRUEBA NO CONCLUYENTE O FALLIDA.");

async Task<HttpStatusCode> SendAsync(
    string name,
    ReserveRequest request)
{
    await gate.Task;

    using var response = await client.PostAsJsonAsync(
        "/api/reservations",
        request);

    var body = await response.Content.ReadAsStringAsync();

    Console.WriteLine(
        $"Solicitud {name}: " +
        $"{(int)response.StatusCode}");

    Console.WriteLine(body);

    return response.StatusCode;
}

public sealed record ReserveRequest(
    Guid ReservationId,
    Guid ProductId,
    Guid OrderId,
    int Quantity);

public sealed record StockResponse(
    Guid ProductId,
    int OnHandQuantity,
    int ReservedQuantity,
    int AvailableQuantity);


