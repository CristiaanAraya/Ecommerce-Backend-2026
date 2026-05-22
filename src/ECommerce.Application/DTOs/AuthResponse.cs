namespace ECommerce.Application.DTOs;

public class AuthResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = null!;
    public UserAuthDto? User { get; set; }
    public string? AccessToken { get; set; }
    public string? RefreshToken { get; set; }
}

public class UserAuthDto
{
    public int Id { get; set; }
    public string Email { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public List<string> Roles { get; set; } = new();
}
