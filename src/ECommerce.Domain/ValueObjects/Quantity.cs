namespace ECommerce.Domain.ValueObjects;

public record Quantity
{
    public int Value { get; init; }

    public Quantity(int value)
    {
        if (value <= 0)
            throw new ArgumentException("La cantidad debe ser mayor a 0", nameof(value));

        if (value > 10000)
            throw new ArgumentException("La cantidad no puede exceder 10000 unidades", nameof(value));

        Value = value;
    }

    public Quantity Add(Quantity other)
    {
        var total = Value + other.Value;
        if (total > 10000)
            throw new InvalidOperationException("La cantidad total excede el máximo permitido");

        return new Quantity(total);
    }

    public Quantity Subtract(Quantity other)
    {
        var result = Value - other.Value;
        if (result <= 0)
            throw new InvalidOperationException("La cantidad resultante debe ser mayor a 0");

        return new Quantity(result);
    }

    public override string ToString() => $"{Value} unidades";

    public static implicit operator int(Quantity quantity) => quantity.Value;
    public static explicit operator Quantity(int value) => new(value);
}
