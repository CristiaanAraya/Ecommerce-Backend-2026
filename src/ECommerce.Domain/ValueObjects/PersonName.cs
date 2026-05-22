namespace ECommerce.Domain.ValueObjects;

public record PersonName
{
    public string FirstName { get; init; }
    public string LastName { get; init; }

    public PersonName(string firstName, string lastName)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("El nombre no puede estar vacío", nameof(firstName));

        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("El apellido no puede estar vacío", nameof(lastName));

        if (firstName.Length > 100)
            throw new ArgumentException("El nombre no puede exceder 100 caracteres", nameof(firstName));

        if (lastName.Length > 100)
            throw new ArgumentException("El apellido no puede exceder 100 caracteres", nameof(lastName));

        FirstName = firstName.Trim();
        LastName = lastName.Trim();
    }

    public string FullName => $"{FirstName} {LastName}";

    public override string ToString() => FullName;
}
