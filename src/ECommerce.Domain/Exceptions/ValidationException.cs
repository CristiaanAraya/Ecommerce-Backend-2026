namespace ECommerce.Domain.Exceptions;

public class ValidationException : DomainException
{
    public Dictionary<string, string[]> Errors { get; }

    public ValidationException(Dictionary<string, string[]> errors)
        : base("One or more validation errors occurred.")
    {
        Errors = errors;
    }

    public ValidationException(string propertyName, string message)
        : base(message)
    {
        Errors = new Dictionary<string, string[]>
        {
            { propertyName, new[] { message } }
        };
    }
}
