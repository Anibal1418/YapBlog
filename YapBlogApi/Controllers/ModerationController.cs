using Microsoft.AspNetCore.Mvc;
using YapBlogApi.Controllers.DTOs;
using YapBlogApi.Models;
using YapBlogApi.Repositories;
using YapBlogApi.Services;

namespace YapBlogApi.Controllers;

/**
 * CONTROLADOR DE MODERACIÓN (ModerationController)
 * Propósito: Gestionar denuncias de la comunidad y acciones administrativas de orden.
 * ¿Quién puede usarlo?: Solo usuarios con rol 'Moderator' o 'Admin'.
 */
[ApiController]
[Route("api/[controller]")]
public class ModerationController : ControllerBase
{
    private readonly IBaseRepository<ContentReport> _reportRepository;
    private readonly IBlogPostRepository _postRepository;
    private readonly INotificationService _notificationService;

    public ModerationController(
        IBaseRepository<ContentReport> reportRepository,
        IBlogPostRepository postRepository,
        INotificationService notificationService)
    {
        _reportRepository = reportRepository;
        _postRepository = postRepository;
        _notificationService = notificationService;
    }

    // Lista todos los reportes activos para el panel de administración.
    [HttpGet("reports")]
    public async Task<ActionResult<IEnumerable<ContentReport>>> GetReports()
    {
        var reports = await _reportRepository.GetAllAsync();
        return Ok(reports.OrderByDescending(r => r.CreatedAt));
    }

    [HttpPost("action")]
    public async Task<IActionResult> PerformAction([FromBody] ModerationActionRequest request)
    {
        var report = await _reportRepository.GetByIdAsync(request.ReportId);
        if (report == null) return NotFound("Report not found.");

        if (request.Decision == ModerationDecision.HideContent || request.Decision == ModerationDecision.DeleteContent)
        {
            if (report.TargetType == ReportTargetType.Post)
            {
                var post = await _postRepository.GetByIdAsync(report.TargetId);
                if (post != null)
                {
                    post.Status = PostStatus.Hidden; // "Take Down"
                    await _postRepository.UpdateAsync(post);
                    await _postRepository.SaveChangesAsync();
                }
            }
        }

        report.MarkReviewed();
        if (request.Decision == ModerationDecision.HideContent || request.Decision == ModerationDecision.DeleteContent)
            report.Status = ReportStatus.Actioned;
        else if (request.Decision == ModerationDecision.NoAction)
            report.Status = ReportStatus.Rejected;

        await _reportRepository.UpdateAsync(report);
        await _reportRepository.SaveChangesAsync();

        return Ok(report);
    }

    [HttpPost("report")]
    public async Task<IActionResult> ReportContent([FromBody] ContentReport report)
    {
        await _reportRepository.AddAsync(report);
        await _reportRepository.SaveChangesAsync();

        // If it's a post, notify the author that their post was reported (system demo)
        if (report.TargetType == ReportTargetType.Post)
        {
            var post = await _postRepository.GetByIdAsync(report.TargetId);
            if (post != null)
            {
                await _notificationService.NotifyPostReportedAsync(report, post.AuthorId);
            }
        }

        return Ok(report);
    }
}
