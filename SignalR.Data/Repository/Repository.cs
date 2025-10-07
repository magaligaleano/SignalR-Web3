using Microsoft.EntityFrameworkCore;
using SignalR.Data.UnitOfWork;
using System.Linq.Expressions;

namespace SignalR.Data.Repository;

/// <summary>
/// Implementación genérica del patrón Repository
/// </summary>
/// <typeparam name="T">Tipo de entidad</typeparam>
public class Repository<T> : IRepository<T> where T : class
{
    private readonly IUnitOfWork _unitOfWork;

    public Repository(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _unitOfWork.Context.Set<T>().ToListAsync();
    }

    public async Task<IEnumerable<T>> GetAllAsync(string includeProperties)
    {
        IQueryable<T> query = _unitOfWork.Context.Set<T>();
        
        if (!string.IsNullOrWhiteSpace(includeProperties))
        {
            foreach (var includeProperty in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(includeProperty.Trim());
            }
        }
        
        return await query.ToListAsync();
    }

    public async Task<T?> GetOneAsync(Expression<Func<T, bool>> predicate)
    {
        return await _unitOfWork.Context.Set<T>()
            .Where(predicate)
            .FirstOrDefaultAsync();
    }

    public async Task<T?> GetOneAsync(Expression<Func<T, bool>> predicate, string includeProperties)
    {
        IQueryable<T> query = _unitOfWork.Context.Set<T>();
        
        if (!string.IsNullOrWhiteSpace(includeProperties))
        {
            foreach (var includeProperty in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(includeProperty.Trim());
            }
        }
        
        return await query.Where(predicate).FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<T>> GetManyAsync(Expression<Func<T, bool>> predicate)
    {
        return await _unitOfWork.Context.Set<T>()
            .Where(predicate)
            .ToListAsync();
    }

    public async Task<IEnumerable<T>> GetManyAsync(Expression<Func<T, bool>> predicate, string includeProperties)
    {
        IQueryable<T> query = _unitOfWork.Context.Set<T>();
        
        if (!string.IsNullOrWhiteSpace(includeProperties))
        {
            foreach (var includeProperty in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(includeProperty.Trim());
            }
        }
        
        return await query.Where(predicate).ToListAsync();
    }

    public async Task AddAsync(T entity)
    {
        if (entity != null)
        {
            await _unitOfWork.Context.Set<T>().AddAsync(entity);
        }
    }

    public async Task UpdateAsync(object id, T entity)
    {
        if (entity != null)
        {
            T? entityToUpdate = await _unitOfWork.Context.Set<T>().FindAsync(id);
            if (entityToUpdate != null)
            {
                _unitOfWork.Context.Entry(entityToUpdate).CurrentValues.SetValues(entity);
            }
        }
    }

    public async Task DeleteAsync(object id)
    {
        T? entity = await _unitOfWork.Context.Set<T>().FindAsync(id);
        if (entity != null)
        {
            _unitOfWork.Context.Set<T>().Remove(entity);
        }
    }

    public async Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate)
    {
        return await _unitOfWork.Context.Set<T>().AnyAsync(predicate);
    }

    public async Task<int> CountAsync(Expression<Func<T, bool>> predicate)
    {
        return await _unitOfWork.Context.Set<T>().CountAsync(predicate);
    }
}
