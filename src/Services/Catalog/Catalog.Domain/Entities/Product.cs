
namespace Catalog.Domain.Entities;

public sealed class Product
{
    public Guid Id { get; private set; }

    public Guid CategoryId { get; private set; }

    public string Name { get; private set; } = string.Empty;
    public string SKU { get; private set; } = string.Empty;

    public string Description { get; private set; }
        = string.Empty;

    public decimal Price { get; private set; }

    public bool IsActive { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime? UpdatedAtUtc { get; private set; }

    private Product()
    {
    }

    public Product(
        Guid categoryId,
        string name,
        string SKU,
        string? description,
        decimal price)
    {
        Id = Guid.NewGuid();
        IsActive = true;
        CreatedAtUtc = DateTime.UtcNow;

        Validate(categoryId, name, SKU, description, price);

        CategoryId = categoryId;
        Name = name.Trim();
        SKU = SKU.Trim().ToUpper();
        Description = description?.Trim() ?? string.Empty;
        Price = price;
    }

    public void Update(
        Guid categoryId,
        string name,
        string? description,
        decimal price)
    {
        Validate(categoryId, SKU, name, description, price);

        CategoryId = categoryId;
        Name = name.Trim();
        Description = description?.Trim() ?? string.Empty;
        Price = price;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void ChangePrice(decimal newPrice)
    {
        ValidatePrice(newPrice);

        Price = newPrice;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    private static void Validate(
        Guid categoryId,
        string name,
        string SKU,
        string? description,
        decimal price)
    {
        if (categoryId == Guid.Empty)
        {
            throw new ArgumentException(
                "La categoría es obligatoria.",
                nameof(categoryId));
        }

        if (string.IsNullOrWhiteSpace(name) ||
            name.Trim().Length < 3 ||
            name.Trim().Length > 100)
        {
            throw new ArgumentException(
                "El nombre debe tener entre 3 y 100 caracteres.",
                nameof(name));
        }
        if (string.IsNullOrWhiteSpace(SKU)){
            throw new ArgumentException(
                "El SKU es obligatorio.",
                nameof(SKU));
        }

        if (SKU.Length > 30)
        {
            throw new ArgumentException(
                "El SKU no puede superar 30 caracteres.",
                nameof(SKU));
        }
        else if (!System.Text.RegularExpressions.Regex.IsMatch(SKU, @"^[a-zA-Z0-9]+$"))
        {
            throw new ArgumentException(
                "El SKU solo puede contener letras y números.",
                nameof(SKU));
        }
        

        if (description?.Trim().Length > 500)
        {
            throw new ArgumentException(
                "La descripción no puede superar 500 caracteres.",
                nameof(description));
        }


        ValidatePrice(price);
    }

    private static void ValidatePrice(decimal price)
    {
        if (price <= 0 || price > 1_000_000m)
        {
            throw new ArgumentOutOfRangeException(
                nameof(price),
                "El precio debe ser mayor que cero y no superar 1,000,000.");
        }

        if (decimal.Round(price, 2) != price)
        {
            throw new ArgumentException(
                "El precio admite un máximo de dos decimales.",
                nameof(price));
        }
    }
}