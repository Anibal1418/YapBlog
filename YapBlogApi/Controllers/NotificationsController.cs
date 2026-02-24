using Microsoft.AspNetCore.Mvc;
using YapBlogApi.Models;
using YapBlogApi.Repositories;

namespace YapBlogApi.Controllers;

/**
 * CONTROLADOR DE NOTIFICACIONES (NotificationsController)
 * Propósito: Canal de entrega de alertas de sistema e interacciones sociales.
 */
/**
 * CONTROLADOR DE NOTIFICACIONES (NotificationsController)
 * Propósito: Canal de entrega de alertas de sistema e interacciones sociales.
 */
[ApiController]
[Route("api/[controller]")]
public class NotificationsController : ControllerBase
{
    private readonly INotificationRepository _notificationRepository;

    public NotificationsController(INotificationRepository notificationRepository)
    {
        _notificationRepository = notificationRepository;
    }

    // Obtiene todas las alertas pendientes (no leídas) de un usuario específico.
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Notification>>> GetNotifications([FromQuery] Guid userId)
    {
        var notifications = await _notificationRepository.GetUnreadByUserIdAsync(userId);
        return Ok(notifications);
    }

    // Marca una alerta como leída para quitarla de la burbuja de avisos.
    [HttpPost("{id}/read")]
    public async Task<IActionResult> MarkAsRead(Guid id)
    {
        var notification = await _notificationRepository.GetByIdAsync(id);
        if (notification == null) return NotFound();

        notification.MarkRead();
        await _notificationRepository.UpdateAsync(notification);
        await _notificationRepository.SaveChangesAsync();
        return Ok();
    }
}
