namespace ECommerce.Domain.Entities;

public class Category : BaseEntity
{
    public required string Name { get; set; } = null!;
    public required string Description { get; set; } = null!;
    public required ICollection<Product> Products { get; set; } = new List<Product>();
}
