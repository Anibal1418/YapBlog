using Microsoft.AspNetCore.Mvc;
using YapBlogApi.Controllers.DTOs;
using YapBlogApi.Models;
using YapBlogApi.Repositories;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace YapBlogApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookmarksController : ControllerBase
{
    private readonly IBookmarkRepository _bookmarkRepository;
    private readonly IBlogPostRepository _postRepository;
    private readonly IUserRepository _userRepository;

    public BookmarksController(
        IBookmarkRepository bookmarkRepository, 
        IBlogPostRepository postRepository,
        IUserRepository userRepository)
    {
        _bookmarkRepository = bookmarkRepository;
        _postRepository = postRepository;
        _userRepository = userRepository;
    }

    [HttpGet("{userId}")]
    public async Task<ActionResult<IEnumerable<PostResponse>>> GetBookmarks(Guid userId)
    {
        var bookmarks = await _bookmarkRepository.GetByUserIdAsync(userId);
        var postIds = bookmarks.Select(b => b.PostId).ToList();
        
        var allPosts = await _postRepository.GetAllAsync();
        var bookmarkedPosts = allPosts.Where(p => postIds.Contains(p.Id)).ToList();

        var authors = await _userRepository.GetAllAsync();

        var response = bookmarkedPosts.Select(p => new PostResponse(
            p.Id,
            p.Title,
            p.Slug,
            p.Summary,
            authors.FirstOrDefault(a => a.Id == p.AuthorId)?.UserName ?? "Unknown",
            p.PublishedAt ?? p.CreatedAt,
            p.CoverImageUrl,
            0, // TotalReactions
            p.Tags,
            "", // AuthorAvatarUrl
            null, // UserReaction
            null // ReactionCounts
        ));

        return Ok(response);
    }

    [HttpPost]
    public async Task<IActionResult> ToggleBookmark([FromBody] BookmarkRequest request)
    {
        var existing = await _bookmarkRepository.GetByUserAndPostAsync(request.UserId, request.PostId);
        
        if (existing != null)
        {
            await _bookmarkRepository.DeleteAsync(existing);
            await _bookmarkRepository.SaveChangesAsync();
            return Ok(new { toggled = "Removed" });
        }
        else
        {
            var bookmark = new Bookmark { UserId = request.UserId, PostId = request.PostId };
            await _bookmarkRepository.AddAsync(bookmark);
            await _bookmarkRepository.SaveChangesAsync();
            return Ok(new { toggled = "Added" });
        }
    }
}

public record BookmarkRequest(Guid UserId, Guid PostId);
