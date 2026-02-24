using System;
using System.Collections.Generic;
using System.Linq;

namespace YapBlogApi.Models;

/**
 * CUENTA DE USUARIO (UserAccount)
 * Propósito: Gestionar la identidad, seguridad y roles de un individuo en el sistema.
 */
public class UserAccount
{
    public Guid Id { get; set; } = Guid.NewGuid(); // Identificador único universal.
    public string UserName { get; set; } = string.Empty; // Apodo de acceso.
    public string Email { get; set; } = string.Empty; // Correo electrónico único.
    public List<UserRole> Roles { get; set; } = new(); // Lista de privilegios asignados.
    
    // Gestión de Moderación
    public bool IsSuspended { get; set; } // Flag de cuenta bloqueada.
    public DateTime? SuspendedUntil { get; set; } // Fecha de fin del bloqueo (si aplica).
    
    // Estadísticas de Sesión
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLoginAt { get; set; }

    /**
     * LÓGICA DE ROLES Y SEGURIDAD
     */
    public bool HasRole(UserRole role) => Roles.Contains(role);

    // Bloquea el acceso al usuario hasta una fecha determinada.
    public void Suspend(DateTime until, string reason)
    {
        IsSuspended = true;
        SuspendedUntil = until;
    }

    // Restaura los privilegios de acceso.
    public void Unsuspend()
    {
        IsSuspended = false;
        SuspendedUntil = null;
    }
}

/**
 * PERFIL DE USUARIO (UserProfile)
 * Propósito: Almacenar la información "estética" y pública del usuario.
 * Para separar la lógica de seguridad (Cuenta) de la presentación (Perfil).
 */
public class UserProfile
{
    public Guid UserId { get; set; } // Vínculo 1:1 con la cuenta de usuario.
    public string DisplayName { get; set; } = string.Empty; // Nombre que otros ven.
    public string Bio { get; set; } = string.Empty; // Breve descripción personal.
    public string AvatarUrl { get; set; } = string.Empty; // Imagen de perfil.
    public string Location { get; set; } = string.Empty;
    public string WebsiteUrl { get; set; } = string.Empty;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Actualiza los campos del perfil en una sola operación.
    public void Update(string displayName, string bio, string avatarUrl, string location, string websiteUrl)
    {
        DisplayName = displayName;
        Bio = bio;
        AvatarUrl = avatarUrl;
        Location = location;
        WebsiteUrl = websiteUrl;
        UpdatedAt = DateTime.UtcNow;
    }
}
