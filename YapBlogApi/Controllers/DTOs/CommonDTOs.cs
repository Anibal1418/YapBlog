using System.Text.Json.Serialization;
using System.Collections.Generic;
using YapBlogApi.Models;

namespace YapBlogApi.Controllers.DTOs;

/**
 * DTOs DE AUTENTICACIÓN
 * LoginRequest: Datos recibidos para iniciar sesión.
 * LoginResponse: Datos enviados al frontend tras una autenticación exitosa.
 */
public record LoginRequest(string Email, string Password);
public record LoginResponse(
    [property: JsonPropertyName("userId")] Guid UserId, 
    [property: JsonPropertyName("userName")] string UserName, 
    [property: JsonPropertyName("roles")] List<string> Roles);

/**
 * RESPUESTAS DE HISTORIAS (PostResponse)
 * Propósito: Estructura ligera para listar historias en el feed principal (Cards).
 */
public record PostResponse(
    Guid Id, 
    string Title, 
    string Slug, 
    string Summary, 
    string AuthorName, 
    DateTime PublishedAt, 
    string CoverImageUrl,
    int TotalReactions,
    List<TagType> Tags,
    string AuthorAvatarUrl = "",
    List<ReactionType>? UserReactions = null,
    Dictionary<ReactionType, int>? ReactionCounts = null);

/**
 * DETALLE DE HISTORIA (PostDetailResponse)
 * Propósito: Contrato completo enviado cuando el usuario entra a leer una historia específica.
 * Incluye: Contenido completo, lista de comentarios y metadatos de interacción.
 */
public record PostDetailResponse(
    Guid Id, 
    string Title, 
    string Summary,
    string Content, 
    string AuthorName, 
    Guid AuthorId,
    DateTime PublishedAt, 
    string CoverImageUrl,
    List<CommentResponse> Comments,
    int TotalReactions,
    List<TagType> Tags,
    string AuthorAvatarUrl = "",
    List<ReactionType>? UserReactions = null,
    bool IsBookmarked = false,
    Dictionary<ReactionType, int>? ReactionCounts = null);

public record CommentResponse(
    Guid Id, 
    string AuthorName, 
    string Content, 
    DateTime CreatedAt);

public record PaginatedPostResponse(
    IEnumerable<PostResponse> Items,
    int TotalItems,
    int Page,
    int TotalPages);

public record ModerationActionRequest(
    Guid ReportId,
    ModerationDecision Decision,
    string Notes);
