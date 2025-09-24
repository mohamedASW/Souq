using Souq.Application.Interfaces.IRepositories;

namespace Souq.Infrastructure.Repositories;
public class RepositoryBase<T> :IRepositoryBase<T>  where T : class
{
    protected readonly IApplicationDbContext _context;
    public RepositoryBase(IApplicationDbContext context)
    {
        _context = context;
    }

    public Task<T> AddAsync(T entity)
    {
        throw new NotImplementedException();
    }

    public Task DeleteAsync(T entity)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<T>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public Task<T?> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task UpdateAsync(T entity)
    {
        throw new NotImplementedException();
    }
}
