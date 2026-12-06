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
        => await _set.FirstOrDefaultAsync(e => e.Id == id);

    public async Task<IReadOnlyList<T>> GetAllAsync()
        => await _set.ToListAsync();

    public async Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate)
        => await _set.FirstOrDefaultAsync(predicate);

    public async Task<IReadOnlyList<T>> FindAsync(
        Expression<Func<T, bool>> predicate,
        params Expression<Func<T, object>>[] includes)
    {
        IQueryable<T> query = _set.Where(predicate);

        foreach (var include in includes)
            query = query.Include(include);

        return await query.ToListAsync();
    }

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
    public async Task<(IReadOnlyList<T> Items, int TotalCount)> FindPagedAsync(
    Expression<Func<T, bool>> predicate,
    int page,
    int pageSize,
    Expression<Func<T, object>> orderBy,
    bool descending,
    params Expression<Func<T, object>>[] includes)
    {
        IQueryable<T> query = _set.Where(predicate);

        foreach (var include in includes)
            query = query.Include(include);

        var total = await query.CountAsync();

        query = descending ? query.OrderByDescending(orderBy) : query.OrderBy(orderBy);

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, total);
    }
    public async Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null)
    => predicate is null
        ? await _set.CountAsync()
        : await _set.CountAsync(predicate);

}