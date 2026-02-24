using Microsoft.EntityFrameworkCore;
using YapBlogApi.Models;

namespace YapBlogApi.Data;

/**
 * CONTEXTO DE BASE DE DATOS (Entity Framework Core)
 * Propósito: Actúa como el puente entre el código C# y la base de datos subyacente.
 * ¿Por qué?: Centraliza la definición del esquema y las reglas de integridad de datos.
 */
public class YapBlogDbContext : DbContext
{
    public YapBlogDbContext(DbContextOptions<YapBlogDbContext> options) : base(options) { }

    // --- Definición de Tablas (DbSets) ---
    
    public DbSet<UserAccount> UserAccounts { get; set; }    // Cuentas de acceso y roles.
    public DbSet<UserProfile> UserProfiles { get; set; }    // Información estética del usuario (biografía, avatar).
    public DbSet<BlogPost> BlogPosts { get; set; }          // El corazón del CMS: Historias y artículos.
    public DbSet<PostComment> PostComments { get; set; }    // Interacciones de texto en los posts.
    public DbSet<Reaction> Reactions { get; set; }          // Sistema de feedback emocional (Like, Love, etc).
    public DbSet<Notification> Notifications { get; set; }  // Alertas para los usuarios (nuevos comentarios, likes).
    public DbSet<ContentReport> ContentReports { get; set; } // Denuncias de contenido inapropiado.
    public DbSet<ModerationCase> ModerationCases { get; set; } // Casos de estudio para el panel admin.
    public DbSet<ModerationAction> ModerationActions { get; set; } // Historial de decisiones tomadas por moderadores.
    public DbSet<Tag> Tags { get; set; }                    // Categorización dinámica de historias.
    public DbSet<Bookmark> Bookmarks { get; set; }          // Historias guardadas por el lector.

    /**
     * CONFIGURACIÓN DEL MODELO (Fluent API)
     * Propósito: Definir restricciones de clave primaria, índices y campos requeridos.
     */
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuración de UserAccount: Clave primaria y validación de nombre.
        modelBuilder.Entity<UserAccount>().HasKey(u => u.Id);
        modelBuilder.Entity<UserAccount>().Property(u => u.UserName).IsRequired();

        // Relación 1:1 implícita entre Cuenta y Perfil.
        modelBuilder.Entity<UserProfile>().HasKey(u => u.UserId);

        // Configuración de BlogPost: Título y Slug (para URLs amigables) son obligatorios.
        modelBuilder.Entity<BlogPost>().HasKey(p => p.Id);
        modelBuilder.Entity<BlogPost>().Property(p => p.Title).IsRequired();
        modelBuilder.Entity<BlogPost>().Property(p => p.Slug).IsRequired();

        // Entidades con Claves Primarias estándar basadas en GUIDs.
        modelBuilder.Entity<PostComment>().HasKey(c => c.Id);
        modelBuilder.Entity<Reaction>().HasKey(r => r.Id);
        modelBuilder.Entity<Notification>().HasKey(n => n.Id);
        modelBuilder.Entity<ContentReport>().HasKey(r => r.Id);
        modelBuilder.Entity<ModerationCase>().HasKey(c => c.Id);
        modelBuilder.Entity<ModerationAction>().HasKey(a => a.Id);

        // Configuración de Tags: Las etiquetas deben tener nombres normalizados únicos para evitar duplicados.
        modelBuilder.Entity<Tag>().HasKey(t => t.Id);
        modelBuilder.Entity<Tag>().HasIndex(t => t.NormalizedName).IsUnique();

        modelBuilder.Entity<Bookmark>().HasKey(b => b.Id);
    }
}
