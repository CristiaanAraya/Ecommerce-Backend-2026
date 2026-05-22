namespace ECommerce.Domain.ValueObjects;

public record ProductDescription
{
    public string Value { get; init; }

    public ProductDescription(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("La descripción no puede estar vacía", nameof(value));

        if (value.Length < 10)
            throw new ArgumentException("La descripción debe tener al menos 10 caracteres", nameof(value));

        if (value.Length > 1000)
            throw new ArgumentException("La descripción no puede exceder 1000 caracteres", nameof(value));

        Value = value.Trim();
    }

    public override string ToString() => Value;

    public static implicit operator string(ProductDescription desc) => desc.Value;
    public static explicit operator ProductDescription(string value) => new(value);
}
