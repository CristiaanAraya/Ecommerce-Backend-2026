namespace ECommerce.Domain.ValueObjects;

public record Sku
{
    public string Value { get; init; }

    public Sku(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("El SKU no puede estar vacío", nameof(value));

        if (value.Length < 3)
            throw new ArgumentException("El SKU debe tener al menos 3 caracteres", nameof(value));

        if (value.Length > 50)
            throw new ArgumentException("El SKU no puede exceder 50 caracteres", nameof(value));

        if (!value.All(c => char.IsLetterOrDigit(c) || c == '-' || c == '_'))
            throw new ArgumentException("El SKU solo puede contener letras, números, guiones y guiones bajos", nameof(value));

        Value = value.ToUpperInvariant();
    }

    public override string ToString() => Value;

    public static implicit operator string(Sku sku) => sku.Value;
    public static explicit operator Sku(string value) => new(value);
}
