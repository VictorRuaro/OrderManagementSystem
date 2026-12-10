
namespace Catalog.Domain.Entities;

public sealed class Category
{
    public Guid Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Description { get; private set; }
        = string.Empty;

    public DateTime CreatedAtUtc { get; private set; }

    private Category()
    {
    }

    public Category(string name, string? description)
    {
        Id = Guid.NewGuid();
        CreatedAtUtc = DateTime.UtcNow;

        Update(name, description);
    }

    public void Update(
        string name,
        string? description)
    {
        if (string.IsNullOrWhiteSpace(name) ||
            name.Trim().Length < 3 ||
            name.Trim().Length > 100)
        {
            throw new ArgumentException(
                "El nombre debe tener entre 3 y 100 caracteres.",
                nameof(name));
        }

        if (description?.Trim().Length > 500)
        {
            throw new ArgumentException(
                "La descripción no puede superar 500 caracteres.",
                nameof(description));
        }

        Name = name.Trim();
        Description = description?.Trim() ?? string.Empty;
    }
}