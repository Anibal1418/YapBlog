using System;

namespace YapBlogApi.Models;

/**
 * ETIQUETA (Tag)
 * Propósito: Organizar historias por categorías temáticas (V29).
 */
public class Tag
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty; // Nombre legible (ej: Tecnología).
    public string NormalizedName { get; set; } = string.Empty; // Nombre para URLs (ej: tecnologia).

    // Actualiza el nombre y genera automáticamente la versión normalizada.
    public void Rename(string newName)
    {
        Name = newName;
        NormalizedName = newName.ToLowerInvariant().Replace(" ", "-");
    }
}

/**
 * MARCADOR (Bookmark)
 * Propósito: Guardar una referencia persistente a un post para un usuario específico.
 */
public class Bookmark
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; } // Usuario que guarda.
    public Guid PostId { get; set; } // Historia guardada.
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
