using Microsoft.AspNetCore.Mvc;
using YapBlogApi.Controllers.DTOs;
using YapBlogApi.Models;
using YapBlogApi.Repositories;
using YapBlogApi.Data;
using Microsoft.EntityFrameworkCore;

namespace YapBlogApi.Controllers;

/**
 * CONTROLADOR DE HISTORIAS (PostsController)
 * Propósito: Gestionar el ciclo de vida completo de los artículos (CRUD) y el feed principal.
 */
[ApiController]
[Route("api/[controller]")]
public class PostsController : ControllerBase
{
    private readonly IBlogPostRepository _postRepository;
    private readonly IUserRepository _userRepository;
    private readonly YapBlogDbContext _context; // Uso de contexto para joins complejos no cubiertos por repos.

    public PostsController(IBlogPostRepository postRepository, IUserRepository userRepository, YapBlogDbContext context)
    {
        _postRepository = postRepository;
        _userRepository = userRepository;
        _context = context;
    }

    /**
     * OBTENER FEED DE HISTORIAS
     * Soporta: Búsqueda por texto (q), filtrado por etiqueta (tag) y paginación.
     */
    [HttpGet]
    public async Task<ActionResult<PaginatedPostResponse>> GetPosts([FromQuery] string? q, [FromQuery] string? tag, [FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] Guid? userId = null)
    {
        var posts = await _postRepository.GetPublishedPostsAsync();
        
        // Filtrado por Búsqueda (Título/Resumen)
        if (!string.IsNullOrEmpty(q))
        {
            var query = q.ToLower();
            posts = posts.Where(p => p.Title.ToLower().Contains(query) || p.Summary.ToLower().Contains(query));
        }

        // Filtrado por Etiqueta (Slug o Nombre)
        if (!string.IsNullOrEmpty(tag))
        {
            if (Enum.TryParse<TagType>(tag, out var tagEnum))
            {
                posts = posts.Where(p => p.Tags.Contains(tagEnum));
            }
        }

        var authors = await _userRepository.GetAllAsync();
        var profiles = await _context.UserProfiles.ToListAsync();
        var totalItems = posts.Count();
        var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
        
        // Lógica de Paginación y Orden (Más reciente primero)
        var pagedPosts = posts
            .OrderByDescending(p => p.PublishedAt ?? p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        // Mapeo a DTO con enriquecimiento de datos (Autor, Reacciones del Usuario Logueado)
        var postDtos = pagedPosts.Select(p => {
            var author = authors.FirstOrDefault(a => a.Id == p.AuthorId);
            var profile = profiles.FirstOrDefault(pr => pr.UserId == p.AuthorId);
            var reactions = _context.Reactions.Where(r => r.TargetId == p.Id && r.TargetType == ReactionTargetType.Post).ToList();
            var reactionCounts = reactions.GroupBy(r => r.Type).ToDictionary(g => g.Key, g => g.Count());
            
            // Verifica si el usuario actual ha reaccionado a este post.
            var userReactions = userId.HasValue && userId.Value != Guid.Empty 
                ? reactions.Where(r => r.UserId == userId.Value).Select(r => r.Type).ToList() 
                : new List<ReactionType>();

            return new PostResponse(
                p.Id,
                p.Title,
                p.Slug,
                p.Summary,
                author?.UserName ?? "Anónimo",
                p.PublishedAt ?? p.CreatedAt,
                p.CoverImageUrl,
                reactions.Count,
                p.Tags,
                profile?.AvatarUrl ?? "",
                userReactions,
                reactionCounts
            );
        });

        return Ok(new PaginatedPostResponse(postDtos, totalItems, page, totalPages));
    }

    /**
     * OBTENER DETALLE DE HISTORIA
     * Devuelve el contenido completo, comentarios, reacciones y estado de marcador.
     */
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PostDetailResponse>> GetPostById(Guid id, [FromQuery] Guid? userId = null)
    {
        var post = await _postRepository.GetByIdAsync(id);
        if (post == null) return NotFound();

        var author = await _userRepository.GetByIdAsync(post.AuthorId);
        var profile = await _context.UserProfiles.FirstOrDefaultAsync(p => p.UserId == post.AuthorId);
        
        // Carga de comentarios no eliminados.
        var comments = await _context.PostComments
            .Where(c => c.PostId == post.Id && !c.IsDeleted)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

        var userList = await _userRepository.GetAllAsync();

        var commentDtos = comments.Select(c => new CommentResponse(
            c.Id,
            userList.FirstOrDefault(u => u.Id == c.AuthorId)?.UserName ?? "Anónimo",
            c.Content,
            c.CreatedAt
        )).ToList();

        var reactions = await _context.Reactions
            .Where(r => r.TargetId == post.Id && r.TargetType == ReactionTargetType.Post)
            .ToListAsync();

        var reactionCounts = reactions.GroupBy(r => r.Type).ToDictionary(g => g.Key, g => g.Count());

        var userReactions = userId.HasValue && userId.Value != Guid.Empty 
            ? reactions.Where(r => r.UserId == userId.Value).Select(r => r.Type).ToList() 
            : new List<ReactionType>();

        // Verifica si el usuario tiene esta historia en sus favoritos (Bookmarks).
        var isBookmarked = userId.HasValue && userId.Value != Guid.Empty && await _context.Bookmarks
            .AnyAsync(b => b.PostId == post.Id && b.UserId == userId.Value);

        return Ok(new PostDetailResponse(
            post.Id,
            post.Title,
            post.Summary,
            post.Content,
            author?.UserName ?? "Anónimo",
            post.AuthorId,
            post.PublishedAt ?? post.CreatedAt,
            post.CoverImageUrl,
            commentDtos,
            reactions.Count,
            post.Tags,
            profile?.AvatarUrl ?? "",
            userReactions,
            isBookmarked,
            reactionCounts
        ));
    }

    // Búsqueda por Slug (Para SEO y links compartibles).
    [HttpGet("slug/{slug}")]
    public async Task<ActionResult<PostDetailResponse>> GetPostBySlug(string slug)
    {
        var post = await _postRepository.GetBySlugAsync(slug);
        if (post == null) return NotFound();
        return await GetPostById(post.Id);
    }

    // Creación de Historias
    [HttpPost]
    public async Task<ActionResult<BlogPost>> CreatePost([FromBody] BlogPost post)
    {
        post.CreatedAt = DateTime.UtcNow;
        // Genera automáticamente el slug basado en el título.
        post.Slug = post.Title.ToLower().Replace(" ", "-");
        await _postRepository.AddAsync(post);
        await _postRepository.SaveChangesAsync();
        return CreatedAtAction(nameof(GetPostBySlug), new { slug = post.Slug }, post);
    }

    // Edición de Historias (Solo Autor)
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdatePost(Guid id, [FromBody] BlogPost postUpdate)
    {
        var post = await _postRepository.GetByIdAsync(id);
        if (post == null) return NotFound();

        // Validación CRÍTICA: Solo el autor original puede editar.
        if (post.AuthorId != postUpdate.AuthorId) return Forbid();

        post.Title = postUpdate.Title;
        post.Summary = postUpdate.Summary;
        post.Content = postUpdate.Content;
        post.CoverImageUrl = postUpdate.CoverImageUrl;
        post.Tags = postUpdate.Tags;
        post.UpdatedAt = DateTime.UtcNow;
        post.Slug = post.Title.ToLower().Replace(" ", "-");

        await _postRepository.UpdateAsync(post);
        await _postRepository.SaveChangesAsync();

        return Ok(post);
    }

    // Eliminación de Historias (Solo Autor)
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeletePost(Guid id, [FromQuery] Guid userId)
    {
        var post = await _postRepository.GetByIdAsync(id);
        if (post == null) return NotFound();

        // Validación: Solo el autor puede borrar.
        if (post.AuthorId != userId) return Forbid();

        await _postRepository.DeleteAsync(post);
        await _postRepository.SaveChangesAsync();

        return NoContent();
    }
    
    // Obtener lista global de etiquetas disponibles (Enums).
    [HttpGet("tags")]
    public ActionResult<IEnumerable<string>> GetTags()
    {
        return Ok(Enum.GetNames(typeof(TagType)).ToList());
    }
}
