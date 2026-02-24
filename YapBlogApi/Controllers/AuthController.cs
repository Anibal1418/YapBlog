using Microsoft.AspNetCore.Mvc;
using YapBlogApi.Controllers.DTOs;
using YapBlogApi.Repositories;

namespace YapBlogApi.Controllers;

/**
 * CONTROLADOR DE AUTENTICACIÓN (AuthController)
 * Propósito: Gestionar el acceso de usuarios al sistema.
 * Nota: En esta versión de demostración, se utiliza un "Mock Login" basado en email sin validación de contraseña de servidor.
 */
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserRepository _userRepository;

    public AuthController(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    // Endpoint de Login: Valida la existencia del usuario y devuelve sus credenciales de sesión.
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
    {
        // En un entorno real, aquí se validaría el hash del password.
        var user = await _userRepository.GetByEmailAsync(request.Email);
        
        if (user == null)
            return Unauthorized("Credenciales inválidas.");

        // Devuelve el perfil básico y los roles para que el frontend habilite funciones (Admin/Autor).
        return Ok(new LoginResponse(
            user.Id, 
            user.UserName, 
            user.Roles.Select(r => r.ToString()).ToList()));
    }
}
