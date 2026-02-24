using System;
using System.Threading.Tasks;
using YapBlogApi.Models;

namespace YapBlogApi.Services;

/**
 * INTERFAZ DEL SERVICIO DE NOTIFICACIONES (INotificationService)
 * Propósito: Definir las reglas para el envío de alertas automáticas en el sistema.
 * ¿Por qué?: Centraliza los eventos que disparan notificaciones para mantener informado al usuario de interacciones sociales.
 */
public interface INotificationService
{
    // Notifica al autor de un post cuando recibe un nuevo comentario.
    Task NotifyCommentCreatedAsync(PostComment comment, Guid postAuthorId);
    
    // Notifica al autor de un comentario cuando alguien le responde (Nesting).
    Task NotifyReplyCreatedAsync(PostComment reply, Guid parentCommentAuthorId);
    
    // Alerta al autor si su post ha sido denunciado por la comunidad.
    Task NotifyPostReportedAsync(ContentReport report, Guid postAuthorId);
    
    // Avisa al usuario si un moderador ha tomado una decisión sobre su contenido.
    Task NotifyModerationActionTakenAsync(ModerationAction action, Guid targetUserId);
    
    // Envío de mensajes arbitrarios del sistema (ej: Bienvenida).
    Task NotifySystemAsync(Guid userId, string title, string message);
}
