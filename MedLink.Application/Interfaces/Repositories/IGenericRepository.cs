using MedLink.Domain.Common;
using System.Linq.Expressions;

namespace MedLink.Application.Interfaces.Repositories;

public interface IGenericRepository<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(Guid id);
    Task<IReadOnlyList<T>> GetAllAsync();
    Task AddAsync(T entity);
    void Update(T entity);
    void Delete(T entity);
    Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate);
    Task<IReadOnlyList<T>> FindAsync(
    Expression<Func<T, bool>> predicate,
    params Expression<Func<T, object>>[] includes);
    Task<(IReadOnlyList<T> Items, int TotalCount)> FindPagedAsync(
    Expression<Func<T, bool>> predicate,
    int page,
    int pageSize,
    Expression<Func<T, object>> orderBy,
    bool descending,
    params Expression<Func<T, object>>[] includes);
    Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null);
}