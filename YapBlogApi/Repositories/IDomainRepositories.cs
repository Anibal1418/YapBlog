using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using YapBlogApi.Models;

namespace YapBlogApi.Repositories;

/**
 * REPOSITORIO DE USUARIOS (IUserRepository)
 * Propósito: Gestionar el acceso a cuentas de usuario mediante criterios específicos.
 */
public interface IUserRepository : IBaseRepository<UserAccount>
{
    // Búsqueda por email para el proceso de Login.
    Task<UserAccount?> GetByEmailAsync(string email);
    
    // Búsqueda por nombre de usuario para validación de perfiles.
    Task<UserAccount?> GetByUserNameAsync(string username);
}

/**
 * REPOSITORIO DE POSTS (IBlogPostRepository)
 * Propósito: Consultar historias filtradas por estado, autor o identificador de URL.
 */
public interface IBlogPostRepository : IBaseRepository<BlogPost>
{
    // Obtiene una historia por su URL amigable (Slug).
    Task<BlogPost?> GetBySlugAsync(string slug);
    
    // Devuelve solo las historias visibles para el público.
    Task<IEnumerable<BlogPost>> GetPublishedPostsAsync();
    
    // Lista de historias creadas por un autor específico.
    Task<IEnumerable<BlogPost>> GetPostsByAuthorAsync(Guid authorId);
}

public interface INotificationRepository : IBaseRepository<Notification>
{
    Task<IEnumerable<Notification>> GetUnreadByUserIdAsync(Guid userId);
}

public interface IBookmarkRepository : IBaseRepository<Bookmark>
{
    Task<IEnumerable<Bookmark>> GetByUserIdAsync(Guid userId);
    Task<Bookmark?> GetByUserAndPostAsync(Guid userId, Guid postId);
}
