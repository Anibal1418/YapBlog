using System.Text.Json.Serialization;

namespace YapBlogApi.Models;

/**
 * DEFINICIONES DE ESTADOS Y ROLES (Enums)
 * Propósito: Centralizar las constantes lógicas del sistema para garantizar consistencia entre el backend y los modelos de datos.
 */

// Roles de Usuario: Determinan los permisos de acceso en la API y el Frontend.
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum UserRole
{
    Reader,    // Puede leer y comentar.
    Author,    // Puede crear y editar sus historias.
    Moderator, // Puede revisar reportes.
    Admin      // Control total del sistema.
}

// Estados del Post: Controlan la visibilidad de las historias en el feed público.
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum PostStatus
{
    Draft,     // Borrador: Solo visible para el autor.
    Published, // Publicado: Visible para todos.
    Archived,  // Archivado: Retirado del feed principal.
    Hidden     // Oculto: Retirado por moderación.
}

// Tipos de Reacciones: Feedback emocional cuantificable.
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ReactionType
{
    Like,
    Dislike,
    Love,
    Laugh,
    Angry,
    Sad
}

// Destino de la Reacción: Permite reutilizar la lógica para posts o comentarios.
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ReactionTargetType
{
    Post,
    Comment
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum NotificationType
{
    CommentOnMyPost,
    ReplyToMyComment,
    MyPostReported,
    ModerationActionTaken,
    System
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ReportStatus
{
    Open,
    Reviewed,
    Actioned,
    Rejected
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ReportReason
{
    Spam,
    Harassment,
    Hate,
    Violence,
    NSFW,
    Other
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ModerationDecision
{
    Warn,
    SuspendUser,
    HideContent,
    DeleteContent,
    NoAction
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ReportTargetType
{
    Post,
    Comment,
    User
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum TagType
{
    Tecnología,
    Programación,
    EstiloDeVida,
    Ciencia,
    Arte,
    Productividad,
    Salud,
    Viajes,
    Cultura,
    Negocios,
    Educación,
    Gastronomía,
    Historia
}
