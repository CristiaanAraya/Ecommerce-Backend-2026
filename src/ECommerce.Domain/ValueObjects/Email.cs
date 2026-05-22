namespace ECommerce.Domain.ValueObjects;

using System.Text.RegularExpressions;

public record Email
{
    public string Value { get; init; }

    public Email(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("El email no puede estar vacío", nameof(value));

        if (value.Length > 254)
            throw new ArgumentException("El email no puede exceder 254 caracteres", nameof(value));

        if (!IsValidEmail(value))
            throw new ArgumentException("El formato del email es inválido", nameof(value));

        Value = value.ToLowerInvariant();
    }

    private static bool IsValidEmail(string email)
    {
        var pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        return Regex.IsMatch(email, pattern);
    }

    public override string ToString() => Value;

    public static implicit operator string(Email email) => email.Value;
    public static explicit operator Email(string value) => new(value);
}
