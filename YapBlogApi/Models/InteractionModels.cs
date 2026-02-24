using System;
using System.Collections.Generic;

namespace YapBlogApi.Models;

/**
 * REACCIÓN (Reaction)
 * Propósito: Feedback atómico (Like, Love, etc) de un usuario hacia un post o comentario.
 */
public class Reaction
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; } // Quién reacciona.
    public Guid TargetId { get; set; } // ID del Post o Comentario.
    public ReactionTargetType TargetType { get; set; } // Discriminador (Post/Comment).
    public ReactionType Type { get; set; } // Tipo de emoción.
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

/**
 * RESUMEN DE REACCIONES (ReactionSummary)
 * Propósito: Estructura de datos optimizada para enviar conteos consolidados al frontend.
 * Evita enviar miles de registros individuales, reduciendo el tráfico de red.
 */
public class ReactionSummary
{
    public Guid TargetId { get; set; }
    // Mapa que asocia cada tipo de reacción con su cantidad total.
    public Dictionary<ReactionType, int> CountsByType { get; set; } = new();
    
    public int Total => CountsByType.Values.Sum();

    public void Increment(ReactionType type)
    {
        if (!CountsByType.ContainsKey(type)) CountsByType[type] = 0;
        CountsByType[type]++;
    }

    public void Decrement(ReactionType type)
    {
        if (CountsByType.ContainsKey(type) && CountsByType[type] > 0)
            CountsByType[type]--;
    }
}

public class Notification
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public NotificationType Type { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string LinkUrl { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public void MarkRead() => IsRead = true;
}
