namespace ECommerce.Domain.Interfaces;

public interface IRoleRepository : IRepository<Entities.Role>
{
    Task<Entities.Role?> GetByNameAsync(string name);
}
