namespace ECommerce.Infrastructure.Middleware;

public class ErrorDetails
{
    public bool Success { get; set; } = false;
    public string Message { get; set; } = null!;
    public Dictionary<string, string[]>? Errors { get; set; }
    public int StatusCode { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
