using System;
using System.Collections.Generic;

namespace YapBlogApi.Models;

/**
 * REPORTE DE CONTENIDO (ContentReport)
 * Propósito: Permitir a la comunidad denunciar contenido que viole las normas.
 * Es la base del sistema de moderación proactiva y reactiva de YapBlog.
 */
public class ContentReport
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ReporterId { get; set; } // Usuario que envía la denuncia.
    public Guid TargetId { get; set; } // ID del Post o Comentario denunciado.
    public ReportTargetType TargetType { get; set; }
    public ReportReason Reason { get; set; } // Motivo (Spam, Acoso, etc).
    public string Details { get; set; } = string.Empty; // Contexto adicional del reportero.
    
    public ReportStatus Status { get; set; } = ReportStatus.Open; // Estado actual (Abierto, Revisado, etc).
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReviewedAt { get; set; }

    // Marca el reporte como atendido por un moderador.
    public void MarkReviewed()
    {
        Status = ReportStatus.Reviewed;
        ReviewedAt = DateTime.UtcNow;
    }
}

/**
 * CASO DE MODERACIÓN (ModerationCase)
 * Propósito: Agrupar una serie de acciones tomadas sobre un reporte específico.
 */
public class ModerationCase
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ReportId { get; set; } // Vínculo con el reporte original.
    public List<ModerationAction> Actions { get; set; } = new();

    public void AddAction(ModerationAction action)
    {
        Actions.Add(action);
    }
}

/**
 * ACCIÓN DE MODERACIÓN (ModerationAction)
 * Propósito: Registro histórico de una decisión administrativa (ej: Ocultar post, Advertir usuario).
 */
public class ModerationAction
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ModeratorId { get; set; } // Quién tomó la decisión.
    public ModerationDecision Decision { get; set; } // Qué se decidió.
    public string Notes { get; set; } = string.Empty; // Justificación de la acción.
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
