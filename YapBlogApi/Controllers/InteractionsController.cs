using Microsoft.AspNetCore.Mvc;
using YapBlogApi.Models;
using YapBlogApi.Repositories;
using YapBlogApi.Services;

namespace YapBlogApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InteractionsController : ControllerBase
{
    private readonly IBaseRepository<Reaction> _reactionRepository;
    private readonly IBaseRepository<PostComment> _commentRepository;
    private readonly IBlogPostRepository _postRepository;
    private readonly INotificationService _notificationService;

    public InteractionsController(
        IBaseRepository<Reaction> reactionRepository,
        IBaseRepository<PostComment> commentRepository,
        IBlogPostRepository postRepository,
        INotificationService notificationService)
    {
        _reactionRepository = reactionRepository;
        _commentRepository = commentRepository;
        _postRepository = postRepository;
        _notificationService = notificationService;
    }

    [HttpPost("react")]
    public async Task<IActionResult> React([FromBody] Reaction reaction)
    {
        // V14 Security: Reject invalid GUIDs (prevents ghost matching if binding fails)
        if (reaction.UserId == Guid.Empty || reaction.TargetId == Guid.Empty)
        {
            return BadRequest("Invalid interaction target or user identity.");
        }

        var existingResult = await _reactionRepository.FindAsync(r => 
            r.UserId == reaction.UserId && 
            r.TargetId == reaction.TargetId && 
            r.TargetType == reaction.TargetType && 
            r.Type == reaction.Type);
        var existing = existingResult.FirstOrDefault();

        if (existing != null)
        {
            await _reactionRepository.DeleteAsync(existing);
            await _reactionRepository.SaveChangesAsync();
            return Ok(new { toggled = "Removed" });
        }

        // V35: Exclusivity for Like/Dislike
        if (reaction.Type == ReactionType.Like || reaction.Type == ReactionType.Dislike)
        {
            var oppositeType = reaction.Type == ReactionType.Like ? ReactionType.Dislike : ReactionType.Like;
            var oppositeResult = await _reactionRepository.FindAsync(r =>
                r.UserId == reaction.UserId &&
                r.TargetId == reaction.TargetId &&
                r.TargetType == reaction.TargetType &&
                r.Type == oppositeType);
            var opposite = oppositeResult.FirstOrDefault();
            if (opposite != null)
            {
                await _reactionRepository.DeleteAsync(opposite);
            }
        }

        await _reactionRepository.AddAsync(reaction);
        await _reactionRepository.SaveChangesAsync();
        return Ok(new { toggled = "Added", reaction });
    }

    [HttpPost("comment")]
    public async Task<IActionResult> Comment([FromBody] PostComment comment)
    {
        await _commentRepository.AddAsync(comment);
        await _commentRepository.SaveChangesAsync();

        // Notify post author (Simplified: get post author)
        var post = await _postRepository.GetByIdAsync(comment.PostId);
        if (post != null)
        {
            await _notificationService.NotifyCommentCreatedAsync(comment, post.AuthorId);
        }

        return Ok(comment);
    }
}
