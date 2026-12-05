using MedLink.Application.Interfaces.Repositories;
using MedLink.Domain.Common;
using MedLink.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace MedLink.Infrastructure.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
{
    private readonly ApplicationDbContext _context;
    private readonly DbSet<T> _set;

    public GenericRepository(ApplicationDbContext context)
    {
        _context = context;
        _set = context.Set<T>();
    }

    public async Task<T?> GetByIdAsync(Guid id)
        => await _set.FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted);

    public async Task<IReadOnlyList<T>> GetAllAsync()
        => await _set.Where(e => !e.IsDeleted).ToListAsync();

    public async Task AddAsync(T entity)
        => await _set.AddAsync(entity);

    public void Update(T entity)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        _set.Update(entity);
    }

    public void Delete(T entity)
    {
        entity.IsDeleted = true;
        entity.UpdatedAt = DateTime.UtcNow;
        _set.Update(entity);
    }
    public async Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate)
    => await _set.Where(e => !e.IsDeleted).FirstOrDefaultAsync(predicate);
    public async Task<IReadOnlyList<T>> FindAsync(
    Expression<Func<T, bool>> predicate,
    params Expression<Func<T, object>>[] includes)
    {
        IQueryable<T> query = _set.Where(e => !e.IsDeleted).Where(predicate);

        foreach (var include in includes)
            query = query.Include(include);

        return await query.ToListAsync();
    }
}
