namespace ECommerce.Domain.ValueObjects;

public record CategoryName
{
    public string Value { get; init; }

    public CategoryName(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("El nombre de la categoría no puede estar vacío", nameof(value));

        if (value.Length < 3)
            throw new ArgumentException("El nombre de la categoría debe tener al menos 3 caracteres", nameof(value));

        if (value.Length > 100)
            throw new ArgumentException("El nombre de la categoría no puede exceder 100 caracteres", nameof(value));

        Value = value.Trim();
    }

    public override string ToString() => Value;

    public static implicit operator string(CategoryName name) => name.Value;
    public static explicit operator CategoryName(string value) => new(value);
}
