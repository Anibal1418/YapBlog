using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace YapBlogApi.Repositories;

/**
 * INTERFAZ DE REPOSITORIO GENÉRICO (IBaseRepository)
 * Propósito: Definir un contrato estándar para operaciones CRUD (Crear, Leer, Actualizar, Borrar).
 * Permite tratar cualquier entidad de la base de datos de manera uniforme, facilitando el mantenimiento.
 */
public interface IBaseRepository<T> where T : class
{
    // Obtiene una entidad por su identificador único.
    Task<T?> GetByIdAsync(Guid id);
    
    // Obtiene todos los registros de la tabla.
    Task<IEnumerable<T>> GetAllAsync();
    
    // Realiza búsquedas personalizadas mediante expresiones Lambda.
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
    
    Task AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(T entity);
    
    // Confirma los cambios pendientes en la base de datos.
    Task SaveChangesAsync();
}
