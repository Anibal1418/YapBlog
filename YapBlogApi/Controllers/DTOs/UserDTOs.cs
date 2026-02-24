using System;

namespace YapBlogApi.Controllers.DTOs;

/**
 * DTOs DE PERFIL DE USUARIO
 * UpdateProfileRequest: Datos recibidos para editar la bio/avatar del usuario.
 * ProfileResponse: Información pública y estadísticas del autor.
 */
public record UpdateProfileRequest(string DisplayName, string Email, string Bio = "", string AvatarUrl = "");

public record ProfileResponse(
    Guid UserId,
    string DisplayName,
    string Email,
    string Bio,
    string AvatarUrl,
    int PostCount, // Cantidad total de historias publicadas.
    DateTime UpdatedAt);
