using System;
using System.Collections.Generic;

namespace YapBlogApi.Models;

/**
 * HISTORIA (BlogPost)
 * Propósito: Entidad principal que representa un artículo o historia en el CMS.
 * Centraliza el contenido, metadatos (Slug, Resumen) y la gestión de estados de publicación.
 */
public class BlogPost
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid AuthorId { get; set; } // Referencia al UserAccount creador.
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty; // Identificador amigable para URLs (V3).
    public string Summary { get; set; } = string.Empty; // Extracto corto para el feed.
    public string Content { get; set; } = string.Empty; // Cuerpo completo de la historia.
    public string CoverImageUrl { get; set; } = string.Empty; // Imagen destacada.
    
    public PostStatus Status { get; set; } = PostStatus.Draft; // Estado inicial: Borrador.
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? PublishedAt { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    // Categorización de la historia (V29).
    public List<TagType> Tags { get; set; } = new();

    // Cambia el estado a Publicado y registra la fecha.
    public void Publish()
    {
        Status = PostStatus.Published;
        PublishedAt = DateTime.UtcNow;
    }

    // Retira la historia de la vista pública sin eliminar los datos.
    public void Archive()
    {
        Status = PostStatus.Archived;
    }
}

/**
 * COMENTARIO (PostComment)
 * Propósito: Representar una opinión o respuesta a una historia.
 * Soporta jerarquía (respuestas a comentarios) y borrado lógico para mantener la integridad de la conversación.
 */
public class PostComment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PostId { get; set; } // Post al que pertenece.
    public Guid AuthorId { get; set; } // Usuario que comenta.
    public Guid? ParentCommentId { get; set; } // Vínculo para respuestas (Nesting).
    public string Content { get; set; } = string.Empty;
    public bool IsDeleted { get; set; } // Flag para borrado lógico.
    
    public bool IsReply => ParentCommentId.HasValue; // Verifica si es una respuesta.
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Realiza un borrado lógico ocultando el texto original pero manteniendo el nodo.
    public void SoftDelete()
    {
        IsDeleted = true;
        Content = "[Contenido eliminado por el usuario]";
    }
}
