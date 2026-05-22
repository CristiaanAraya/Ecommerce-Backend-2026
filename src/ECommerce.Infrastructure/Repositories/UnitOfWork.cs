using ECommerce.Domain.Interfaces;
using ECommerce.Infrastructure.Persistence;

namespace ECommerce.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ECommerceDbContext _context;
    private IProductRepository _productRepository;
    private ICategoryRepository _categoryRepository;
    private IUserRepository _userRepository;
    private IRoleRepository _roleRepository;

    public UnitOfWork(ECommerceDbContext context)
    {
        _context = context;
    }

    public IProductRepository Products
    {
        get { return _productRepository ??= new ProductRepository(_context); }
    }

    public ICategoryRepository Categories
    {
        get { return _categoryRepository ??= new CategoryRepository(_context); }
    }

    public IUserRepository Users
    {
        get { return _userRepository ??= new UserRepository(_context); }
    }

    public IRoleRepository Roles
    {
        get { return _roleRepository ??= new RoleRepository(_context); }
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context?.Dispose();
    }
}
