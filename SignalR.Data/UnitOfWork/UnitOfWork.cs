using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using SignalR.Data.EF;
using SignalR.Data.Repository;

namespace SignalR.Data.UnitOfWork;

/// <summary>
/// Implementación del patrón Unit of Work
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private Dictionary<Type, object>? _repositories;
    private IDbContextTransaction? _transaction;
    private bool _disposed;

    public SignalRDbContext Context { get; }

    public UnitOfWork(SignalRDbContext context)
    {
        Context = context;
        _disposed = false;
    }

    public IRepository<TEntity> GetRepository<TEntity>() where TEntity : class
    {
        _repositories ??= new Dictionary<Type, object>();

        var type = typeof(TEntity);
        if (!_repositories.ContainsKey(type))
        {
            _repositories[type] = new Repository<TEntity>(this);
        }

        return (IRepository<TEntity>)_repositories[type];
    }

    public async Task<bool> SaveAsync()
    {
        try
        {
            return await Context.SaveChangesAsync() > 0;
        }
        catch (Exception)
        {
            // Log the exception here if needed
            throw;
        }
    }

    public async Task BeginTransactionAsync()
    {
        if (_transaction != null)
        {
            throw new InvalidOperationException("Una transacción ya está en progreso.");
        }

        _transaction = await Context.Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        if (_transaction == null)
        {
            throw new InvalidOperationException("No hay una transacción activa para confirmar.");
        }

        try
        {
            await SaveAsync();
            await _transaction.CommitAsync();
        }
        catch
        {
            await RollbackTransactionAsync();
            throw;
        }
        finally
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync()
    {
        if (_transaction == null)
        {
            throw new InvalidOperationException("No hay una transacción activa para revertir.");
        }

        try
        {
            await _transaction.RollbackAsync();
        }
        finally
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed && disposing)
        {
            _transaction?.Dispose();
            Context.Dispose();
        }
        _disposed = true;
    }
}
