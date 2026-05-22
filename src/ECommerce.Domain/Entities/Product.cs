namespace ECommerce.Domain.Entities;

using ECommerce.Domain.Exceptions;

public class Product : BaseEntity
{
    public required string Name { get; set; } = null!;
    public required string Description { get; set; } = null!;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public required string Sku { get; set; } = null!;
    public int CategoryId { get; set; }
    public required Category Category { get; set; } = null!;

    public void Reserve(int quantity)
    {
        if (quantity > Stock)
            throw new InsufficientStockException(quantity, Stock);

        Stock -= quantity;
    }
}
