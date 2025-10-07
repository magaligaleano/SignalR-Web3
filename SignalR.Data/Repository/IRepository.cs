using System.Linq.Expressions;

namespace SignalR.Data.Repository;

/// <summary>
/// Interface genérica para el patrón Repository
/// </summary>
/// <typeparam name="T">Tipo de entidad</typeparam>
public interface IRepository<T> where T : class
{
    /// <summary>
    /// Obtiene todas las entidades
    /// </summary>
    /// <returns>Lista de entidades</returns>
    Task<IEnumerable<T>> GetAllAsync();

    /// <summary>
    /// Obtiene todas las entidades con propiedades incluidas
    /// </summary>
    /// <param name="includeProperties">Propiedades a incluir separadas por coma</param>
    /// <returns>Lista de entidades con propiedades incluidas</returns>
    Task<IEnumerable<T>> GetAllAsync(string includeProperties);

    /// <summary>
    /// Obtiene una entidad que cumple con el predicado
    /// </summary>
    /// <param name="predicate">Expresión lambda para filtrar</param>
    /// <returns>Entidad encontrada o null</returns>
    Task<T?> GetOneAsync(Expression<Func<T, bool>> predicate);

    /// <summary>
    /// Obtiene una entidad que cumple con el predicado incluyendo propiedades
    /// </summary>
    /// <param name="predicate">Expresión lambda para filtrar</param>
    /// <param name="includeProperties">Propiedades a incluir separadas por coma</param>
    /// <returns>Entidad encontrada o null</returns>
    Task<T?> GetOneAsync(Expression<Func<T, bool>> predicate, string includeProperties);

    /// <summary>
    /// Obtiene múltiples entidades que cumplen con el predicado
    /// </summary>
    /// <param name="predicate">Expresión lambda para filtrar</param>
    /// <returns>Lista de entidades que cumplen el predicado</returns>
    Task<IEnumerable<T>> GetManyAsync(Expression<Func<T, bool>> predicate);

    /// <summary>
    /// Obtiene múltiples entidades que cumplen con el predicado incluyendo propiedades
    /// </summary>
    /// <param name="predicate">Expresión lambda para filtrar</param>
    /// <param name="includeProperties">Propiedades a incluir separadas por coma</param>
    /// <returns>Lista de entidades que cumplen el predicado</returns>
    Task<IEnumerable<T>> GetManyAsync(Expression<Func<T, bool>> predicate, string includeProperties);

    /// <summary>
    /// Agrega una nueva entidad
    /// </summary>
    /// <param name="entity">Entidad a agregar</param>
    Task AddAsync(T entity);

    /// <summary>
    /// Actualiza una entidad existente
    /// </summary>
    /// <param name="id">ID de la entidad</param>
    /// <param name="entity">Entidad con los nuevos datos</param>
    Task UpdateAsync(object id, T entity);

    /// <summary>
    /// Elimina una entidad
    /// </summary>
    /// <param name="id">ID de la entidad a eliminar</param>
    Task DeleteAsync(object id);

    /// <summary>
    /// Verifica si existe una entidad que cumple con el predicado
    /// </summary>
    /// <param name="predicate">Expresión lambda para filtrar</param>
    /// <returns>True si existe, false en caso contrario</returns>
    Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);

    /// <summary>
    /// Cuenta las entidades que cumplen con el predicado
    /// </summary>
    /// <param name="predicate">Expresión lambda para filtrar</param>
    /// <returns>Número de entidades</returns>
    Task<int> CountAsync(Expression<Func<T, bool>> predicate);
}
