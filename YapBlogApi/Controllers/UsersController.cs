using Microsoft.AspNetCore.Mvc;
using YapBlogApi.Models;
using YapBlogApi.Repositories;
using YapBlogApi.Controllers.DTOs;
using System.Threading.Tasks;
using System;

namespace YapBlogApi.Controllers;

/**
 * CONTROLADOR DE USUARIOS (UsersController)
 * Propósito: Gestionar la información de perfiles públicos y datos de cuenta.
 */
[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IBaseRepository<UserProfile> _profileRepository;
    private readonly IUserRepository _userRepository;
    private readonly IBlogPostRepository _postRepository;

    public UsersController(IBaseRepository<UserProfile> profileRepository, IUserRepository userRepository, IBlogPostRepository postRepository)
    {
        _profileRepository = profileRepository;
        _userRepository = userRepository;
        _postRepository = postRepository;
    }

    // Obtiene el perfil público de un usuario, incluyendo su conteo de historias.
    [HttpGet("profile/{userId}")]
    public async Task<ActionResult<ProfileResponse>> GetProfile(Guid userId)
    {
        var account = await _userRepository.GetByIdAsync(userId);
        if (account == null) return NotFound("Cuenta no encontrada.");

        var profileResult = await _profileRepository.FindAsync(p => p.UserId == userId);
        var profile = profileResult.FirstOrDefault();
        
        if (profile == null)
        {
            // Inicialización automática de perfil si es la primera vez que se consulta.
            profile = new UserProfile 
            { 
                UserId = userId, 
                DisplayName = account.UserName,
                UpdatedAt = DateTime.UtcNow 
            };
            await _profileRepository.AddAsync(profile);
            await _profileRepository.SaveChangesAsync();
        }

        // Conteo dinámico de historias publicadas por el usuario.
        var allPosts = await _postRepository.GetAllAsync();
        var postCount = allPosts.Count(p => p.AuthorId == userId && p.Status == PostStatus.Published);

        return Ok(new ProfileResponse(
            profile.UserId,
            profile.DisplayName,
            account.Email,
            profile.Bio,
            profile.AvatarUrl,
            postCount,
            profile.UpdatedAt
        ));
    }

    [HttpPut("profile/{userId}")]
    public async Task<IActionResult> UpdateProfile(Guid userId, [FromBody] UpdateProfileRequest request)
    {
        var account = await _userRepository.GetByIdAsync(userId);
        if (account == null) return NotFound("User account not found.");

        var profileResult = await _profileRepository.FindAsync(p => p.UserId == userId);
        var profile = profileResult.FirstOrDefault();
        
        bool isNew = false;
        if (profile == null)
        {
            profile = new UserProfile { UserId = userId };
            isNew = true;
        }

        // Update Account Details
        if (!string.IsNullOrEmpty(request.DisplayName)) account.UserName = request.DisplayName;
        if (!string.IsNullOrEmpty(request.Email)) account.Email = request.Email;
        await _userRepository.UpdateAsync(account);

        // Update Profile Details
        profile.DisplayName = request.DisplayName;
        if (request.Bio != null) profile.Bio = request.Bio;
        if (request.AvatarUrl != null) profile.AvatarUrl = request.AvatarUrl;
        profile.UpdatedAt = DateTime.UtcNow;

        if (isNew)
        {
            await _profileRepository.AddAsync(profile);
        }
        else
        {
            await _profileRepository.UpdateAsync(profile);
        }

        await _profileRepository.SaveChangesAsync();
        await _userRepository.SaveChangesAsync();

        return Ok(new {
            profile,
            email = account.Email
        });
    }
}
