using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using YapBlogApi.Data;

namespace YapBlogApi.Repositories;

/**
 * IMPLEMENTACIÓN DEL REPOSITORIO GENÉRICO (BaseRepository)
 * Propósito: Proporcionar la lógica concreta para interactuar con Entity Framework Core.
 * Evita repetir código de acceso a datos en cada controlador o servicio.
 */
public class BaseRepository<T> : IBaseRepository<T> where T : class
{
    protected readonly YapBlogDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public BaseRepository(YapBlogDbContext context)
    {
        _context = context;
        _dbSet = _context.Set<T>(); // Accede a la tabla específica del tipo T.
    }

    public async Task<T?> GetByIdAsync(Guid id)
    {
        return await _dbSet.FindAsync(id);
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _dbSet.ToListAsync();
    }

    // Filtra datos asíncronamente en el servidor.
    public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
    {
        return await _dbSet.Where(predicate).ToListAsync();
    }

    public async Task AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
    }

    // Adjunta la entidad al contexto y la marca como modificada para su actualización.
    public Task UpdateAsync(T entity)
    {
        _dbSet.Attach(entity);
        _context.Entry(entity).State = EntityState.Modified;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(T entity)
    {
        _dbSet.Remove(entity);
        return Task.CompletedTask;
    }

    // Persiste todos los cambios realizados en el contexto.
    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
