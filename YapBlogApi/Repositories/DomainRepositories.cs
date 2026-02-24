using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using YapBlogApi.Data;
using YapBlogApi.Models;

namespace YapBlogApi.Repositories;

/**
 * IMPLEMENTACIÓN DE REPOSITORIO DE USUARIOS
 */
public class UserRepository : BaseRepository<UserAccount>, IUserRepository
{
    public UserRepository(YapBlogDbContext context) : base(context) { }

    public async Task<UserAccount?> GetByEmailAsync(string email)
    {
        // Uso de FirstOrDefaultAsync para obtener una coincidencia única.
        return await _dbSet.FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<UserAccount?> GetByUserNameAsync(string username)
    {
        return await _dbSet.FirstOrDefaultAsync(u => u.UserName == username);
    }
}

public class BlogPostRepository : BaseRepository<BlogPost>, IBlogPostRepository
{
    public BlogPostRepository(YapBlogDbContext context) : base(context) { }

    public async Task<BlogPost?> GetBySlugAsync(string slug)
    {
        return await _dbSet.FirstOrDefaultAsync(p => p.Slug == slug);
    }

    // Filtra historias por estado 'Published' para el feed principal.
    public async Task<IEnumerable<BlogPost>> GetPublishedPostsAsync()
    {
        return await _dbSet.Where(p => p.Status == PostStatus.Published).ToListAsync();
    }

    public async Task<IEnumerable<BlogPost>> GetPostsByAuthorAsync(Guid authorId)
    {
        return await _dbSet.Where(p => p.AuthorId == authorId).ToListAsync();
    }
}

public class NotificationRepository : BaseRepository<Notification>, INotificationRepository
{
    public NotificationRepository(YapBlogDbContext context) : base(context) { }

    public async Task<IEnumerable<Notification>> GetUnreadByUserIdAsync(Guid userId)
    {
        return await _dbSet.Where(n => n.UserId == userId && !n.IsRead).ToListAsync();
    }
}

public class BookmarkRepository : BaseRepository<Bookmark>, IBookmarkRepository
{
    public BookmarkRepository(YapBlogDbContext context) : base(context) { }

    public async Task<IEnumerable<Bookmark>> GetByUserIdAsync(Guid userId)
    {
        return await _dbSet.Where(b => b.UserId == userId).OrderByDescending(b => b.CreatedAt).ToListAsync();
    }

    public async Task<Bookmark?> GetByUserAndPostAsync(Guid userId, Guid postId)
    {
        return await _dbSet.FirstOrDefaultAsync(b => b.UserId == userId && b.PostId == postId);
    }
}
