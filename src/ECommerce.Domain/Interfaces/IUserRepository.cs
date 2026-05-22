namespace ECommerce.Domain.Interfaces;

public interface IUserRepository : IRepository<Entities.User>
{
    Task<Entities.User?> GetByEmailAsync(string email);
    Task<Entities.User?> GetByIdWithRolesAsync(int id);
}
