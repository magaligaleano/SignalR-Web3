using Microsoft.EntityFrameworkCore;
using SignalR.Data.EF;
using SignalR.Data.Repository;

namespace SignalR.Data.UnitOfWork;

/// <summary>
/// Interface para el patrón Unit of Work
/// </summary>
public interface IUnitOfWork : IDisposable
{
    /// <summary>
    /// Obtiene un repositorio para la entidad especificada
    /// </summary>
    /// <typeparam name="TEntity">Tipo de entidad</typeparam>
    /// <returns>Repositorio para la entidad</returns>
    IRepository<TEntity> GetRepository<TEntity>() where TEntity : class;

    /// <summary>
    /// Contexto de base de datos
    /// </summary>
    SignalRDbContext Context { get; }

    /// <summary>
    /// Guarda todos los cambios pendientes en la base de datos
    /// </summary>
    /// <returns>True si se guardaron cambios, false en caso contrario</returns>
    Task<bool> SaveAsync();

    /// <summary>
    /// Inicia una transacción de base de datos
    /// </summary>
    /// <returns>Transacción iniciada</returns>
    Task BeginTransactionAsync();

    /// <summary>
    /// Confirma la transacción actual
    /// </summary>
    Task CommitTransactionAsync();

    /// <summary>
    /// Revierte la transacción actual
    /// </summary>
    Task RollbackTransactionAsync();
}
