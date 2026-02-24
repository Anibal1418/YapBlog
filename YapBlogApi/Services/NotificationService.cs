using System;
using System.Threading.Tasks;
using YapBlogApi.Models;
using YapBlogApi.Repositories;

namespace YapBlogApi.Services;

/**
 * SERVICIO DE NOTIFICACIONES (NotificationService)
 * Propósito: Implementar la lógica de creación y persistencia de alertas de usuario.
 */
public class NotificationService : INotificationService
{
    private readonly INotificationRepository _notificationRepository;

    // Inyección de dependencia para acceder a la persistencia de notificaciones.
    public NotificationService(INotificationRepository notificationRepository)
    {
        _notificationRepository = notificationRepository;
    }

    public async Task NotifyCommentCreatedAsync(PostComment comment, Guid postAuthorId)
    {
        // Regla de Negocio: No enviar notificaciones si el autor comenta su propia historia.
        if (comment.AuthorId == postAuthorId) return;

        var notification = new Notification
        {
            UserId = postAuthorId,
            Type = NotificationType.CommentOnMyPost,
            Title = "Nuevo Comentario",
            Message = $"Alguien ha comentado en tu historia.",
            LinkUrl = $"#/post/{comment.PostId}", // Enlace directo para visualización SPA.
            CreatedAt = DateTime.UtcNow
        };

        await _notificationRepository.AddAsync(notification);
        await _notificationRepository.SaveChangesAsync();
    }

    public async Task NotifyReplyCreatedAsync(PostComment reply, Guid parentCommentAuthorId)
    {
        if (reply.AuthorId == parentCommentAuthorId) return;

        var notification = new Notification
        {
            UserId = parentCommentAuthorId,
            Type = NotificationType.ReplyToMyComment,
            Title = "Nueva Respuesta",
            Message = $"Han respondido a tu comentario.",
            LinkUrl = $"#/post/{reply.PostId}",
            CreatedAt = DateTime.UtcNow
        };

        await _notificationRepository.AddAsync(notification);
        await _notificationRepository.SaveChangesAsync();
    }

    public async Task NotifyPostReportedAsync(ContentReport report, Guid postAuthorId)
    {
        var notification = new Notification
        {
            UserId = postAuthorId,
            Type = NotificationType.MyPostReported,
            Title = "Historia Reportada",
            Message = "Una de tus historias ha sido reportada para revisión.",
            LinkUrl = $"#/post/{report.TargetId}",
            CreatedAt = DateTime.UtcNow
        };

        await _notificationRepository.AddAsync(notification);
        await _notificationRepository.SaveChangesAsync();
    }

    public async Task NotifyModerationActionTakenAsync(ModerationAction action, Guid targetUserId)
    {
        var notification = new Notification
        {
            UserId = targetUserId,
            Type = NotificationType.ModerationActionTaken,
            Title = "Acción de Moderación",
            Message = $"Un moderador ha tomado una decisión: {action.Decision}.",
            CreatedAt = DateTime.UtcNow
        };

        await _notificationRepository.AddAsync(notification);
        await _notificationRepository.SaveChangesAsync();
    }

    public async Task NotifySystemAsync(Guid userId, string title, string message)
    {
        var notification = new Notification
        {
            UserId = userId,
            Type = NotificationType.System,
            Title = title,
            Message = message,
            CreatedAt = DateTime.UtcNow
        };

        await _notificationRepository.AddAsync(notification);
        await _notificationRepository.SaveChangesAsync();
    }
}
