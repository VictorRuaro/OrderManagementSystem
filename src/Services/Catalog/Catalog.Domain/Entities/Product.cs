
namespace Catalog.Domain.Entities;

public sealed class Product
{
    private const int MaxPrice = 1000000;
    private const int MaxDescriptionLength = 500;
    private const int MaxNameLength = 100;
    private const int MinNameLength = 3;

    public Guid Id { get; private set; }

    public string Name { get; private set; }

    public string Description { get; private set; }

    public decimal Price { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public Product(
        string name,
        string description,
        decimal price)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "El nombre es obligatorio.",
                nameof(name));
        }

        if (name.Length < MinNameLength || name.Length > MaxNameLength)
        {
            throw new ArgumentException(
                $"El Nombre debe tener mínimo {MinNameLength} caracteres y máximo {MaxNameLength} de longitud.",
                nameof(name));
        }

        if (description.Length > MaxDescriptionLength)
        {
            throw new ArgumentException(
                $"La Descripción debe tener un máximo {MaxDescriptionLength} caracteres de longitud.",
                nameof(description));
        }

        if (price <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(price),
                "El precio debe ser mayor que cero.");
        }

        if (price > MaxPrice)
        {
            throw new ArgumentOutOfRangeException(
                nameof(price),
                $"El precio debe ser menor a {MaxPrice.ToString("N0")}.");
        }

        Id = Guid.NewGuid();
        Name = name.Trim();
        Description = description?.Trim() ?? string.Empty;
        Price = price;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void ChangePrice(decimal newPrice)
    {
        if (newPrice <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(newPrice),
                "El precio debe ser mayor que cero.");
        }

        Price = newPrice;
    }
}
