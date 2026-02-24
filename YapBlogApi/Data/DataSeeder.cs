using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using YapBlogApi.Data;
using YapBlogApi.Models;

namespace YapBlogApi.Data;

/**
 * SEMBRADOR DE DATOS (Data Seeder)
 * Propósito: Poblar la base de datos con contenido inicial para pruebas y demostraciones.
 * ¿Por qué?: Permite tener una experiencia de usuario completa desde el primer inicio, con autores, historias y comentarios reales.
 */
public static class DataSeeder
{
    public static async Task SeedAsync(YapBlogDbContext context)
    {
        /**
         * LIMPIEZA DE "GHOST REACTIONS" (V16)
         * Propósito: Eliminar reacciones huérfanas o asociadas a identidades vacías del sistema.
         */
        var ghostReactions = await context.Reactions.Where(r => r.UserId == Guid.Empty).ToListAsync();
        if (ghostReactions.Any())
        {
            context.Reactions.RemoveRange(ghostReactions);
            await context.SaveChangesAsync();
        }

        // Evitar duplicar datos si la base de datos ya tiene usuarios.
        if (await context.UserAccounts.AnyAsync()) return;

        /**
         * IDENTIDADES FIJAS (Fixed Personas)
         * Propósito: Definir usuarios con roles específicos y GUIDs permanentes para facilitar el ruteo y pruebas.
         */
        var adminId = Guid.Parse("67f677d3-cf5e-4c74-839f-ea606d76472b"); // Anibal (Admin)
        var authorId = Guid.Parse("92461a52-d125-4b3e-9964-b7787612f122"); // Luis (Autor)
        var readerId = Guid.Parse("3ddff96d-9117-49cd-98d9-0cf7d662952c"); // Angel (Lector)
        var guestId = Guid.Parse("f9e1e1e1-e1e1-4e1e-9e1e-1e1e1e1e1e1e"); // Perfil Invitado

        // Creación de Cuentas de Usuario.
        var users = new List<UserAccount>
        {
            new UserAccount { Id = adminId, UserName = "Anibal", Email = "admin@yapblog.com", Roles = new List<UserRole> { UserRole.Admin, UserRole.Moderator, UserRole.Author } },
            new UserAccount { Id = authorId, UserName = "Luis", Email = "author@yapblog.com", Roles = new List<UserRole> { UserRole.Author } },
            new UserAccount { Id = readerId, UserName = "Angel", Email = "reader@yapblog.com", Roles = new List<UserRole> { UserRole.Reader } },
            new UserAccount { Id = guestId, UserName = "Guest", Email = "guest@yapblog.com", Roles = new List<UserRole> { UserRole.Reader } }
        };

        // Creación de Perfiles Estéticos (Bio/Avatar).
        var profiles = new List<UserProfile>
        {
            new UserProfile { UserId = adminId, DisplayName = "Anibal (Administrador)", Bio = "Arquitecto del sistema y jefe de moderación de YapBlog." },
            new UserProfile { UserId = authorId, DisplayName = "Luis el Escritor", Bio = "Periodista galardonado y narrador digital de historias." },
            new UserProfile { UserId = readerId, DisplayName = "Angel", Bio = "Lector apasionado y miembro activo de la comunidad." },
            new UserProfile { UserId = guestId, DisplayName = "Lector Invitado", Bio = "Explorando el mundo de historias de YapBlog." }
        };

        await context.UserAccounts.AddRangeAsync(users);
        await context.UserProfiles.AddRangeAsync(profiles);

        // Seed Tags
        var tags = new List<Tag>
        {
            new Tag { Id = Guid.NewGuid(), Name = "Tecnología", NormalizedName = "tecnologia" },
            new Tag { Id = Guid.NewGuid(), Name = "Estilo de Vida", NormalizedName = "estilo-de-vida" },
            new Tag { Id = Guid.NewGuid(), Name = "Programación", NormalizedName = "programacion" }
        };
        await context.Tags.AddRangeAsync(tags);

        // Seed Posts
        string longContent = @"Esta es una inmersión profunda en los principios de diseño moderno que están dando forma al futuro de la web.
El diseño no es solo lo que parece y se siente; el diseño es cómo funciona.

En esta exploración de varios párrafos, discutiremos:
1. La importancia de la tipografía en el enfoque del usuario.
2. Cómo las paletas de colores influyen en el comportamiento psicológico.
3. El auge del 'glassmorphism' y la estética esmerilada.
4. Estrategias de diseño que priorizan el rendimiento para audiencias globales.

Cada línea de este contenido está diseñada para mostrar cómo YapBlog maneja artículos complejos y de varias líneas sin romper el diseño.
Ya sea que estés escribiendo un manual técnico o un diario personal, nuestra plataforma proporciona el espacio que tus palabras merecen.

Finalmente, concluimos que la simplicidad es la máxima sofisticación. Al eliminar lo innecesario, permitimos que lo esencial hable.";

        var posts = new List<BlogPost>
        {
            new BlogPost 
            { 
                Id = Guid.NewGuid(), 
                AuthorId = authorId, 
                Title = "El Arte del Diseño Minimalista", 
                Slug = "el-arte-del-diseno-minimalista", 
                Summary = "Cómo la simplicidad puede crear más impacto en las interfaces web modernas.", 
                Content = longContent, 
                CoverImageUrl = "https://images.unsplash.com/photo-1510172951991-856a654063f9?auto=format&fit=crop&q=80&w=1200",
                Status = PostStatus.Published,
                PublishedAt = DateTime.UtcNow.AddDays(-5),
                Tags = new List<TagType> { TagType.Arte, TagType.Tecnología, TagType.EstiloDeVida }
            },
            new BlogPost 
            { 
                Id = Guid.NewGuid(), 
                AuthorId = authorId, 
                Title = "Dominando el Flujo de Trabajo Digital", 
                Slug = "dominando-el-flujo-de-trabajo-digital", 
                Summary = "Optimiza tu rutina diaria con estas herramientas de productividad de élite.", 
                Content = "La productividad no se trata de hacer más, sino de hacer lo que realmente importa mediante sistemas optimizados.\n\n" + longContent, 
                CoverImageUrl = "https://images.unsplash.com/photo-1486312338219-ce68d2c6f44d?auto=format&fit=crop&q=80&w=1200",
                Status = PostStatus.Published,
                PublishedAt = DateTime.UtcNow.AddDays(-2),
                Tags = new List<TagType> { TagType.Productividad, TagType.Negocios }
            },
            new BlogPost 
            { 
                Id = Guid.NewGuid(), 
                AuthorId = adminId, 
                Title = "El Futuro de la Inteligencia Artificial", 
                Slug = "el-futuro-de-la-ia", 
                Summary = "¿Hacia dónde nos dirigimos en la próxima década de automatización?", 
                Content = "La IA está redefiniendo los límites de la creatividad humana y la eficiencia técnica.\n\n" + longContent, 
                CoverImageUrl = "https://images.unsplash.com/photo-1677442136019-21780ecad995?auto=format&fit=crop&q=80&w=1200",
                Status = PostStatus.Published,
                PublishedAt = DateTime.UtcNow.AddDays(-10),
                Tags = new List<TagType> { TagType.Tecnología, TagType.Ciencia, TagType.Programación }
            }
        };
        await context.BlogPosts.AddRangeAsync(posts);

        // V20: Diversified Unique Posts
        var uniquePosts = new List<BlogPost>
        {
            new BlogPost {
                Id = Guid.NewGuid(), AuthorId = adminId, Title = "Viaje Gastronómico por México", Slug = "viaje-gastronomico-mexico",
                Summary = "Un recorrido por los sabores más profundos del corazón de Mesoamérica.",
                Content = "Desde los mercados de Oaxaca hasta la alta cocina de CDMX, la gastronomía mexicana es un patrimonio vivo. El mole, los tacos al pastor y el mezcal cuentan historias de milenios. " + longContent,
                CoverImageUrl = "https://images.unsplash.com/photo-1565299624946-b28f40a0ae38?auto=format&fit=crop&q=80&w=1200",
                Status = PostStatus.Published, PublishedAt = DateTime.UtcNow.AddHours(-24),
                Tags = new List<TagType> { TagType.Gastronomía, TagType.Viajes, TagType.Cultura }
            },
            new BlogPost {
                Id = Guid.NewGuid(), AuthorId = authorId, Title = "Secretos de la Productividad Remota", Slug = "secretos-productividad-remota",
                Summary = "Cómo mantener el enfoque y la cordura trabajando desde la comodidad de tu hogar.",
                Content = "El trabajo remoto ha llegado para quedarse. Pero, ¿cómo separar la vida personal de la profesional cuando ambas ocurren en el mismo lugar? La clave está en los rituales y la desconexión. " + longContent,
                CoverImageUrl = "https://images.unsplash.com/photo-1527689368864-3a821dbccc34?auto=format&fit=crop&q=80&w=1200",
                Status = PostStatus.Published, PublishedAt = DateTime.UtcNow.AddHours(-36),
                Tags = new List<TagType> { TagType.Productividad, TagType.Negocios, TagType.EstiloDeVida }
            },
            new BlogPost {
                Id = Guid.NewGuid(), AuthorId = adminId, Title = "La Evolución del Cine en el Siglo XXI", Slug = "evolucion-cine-siglo-21",
                Summary = "Del celuloide a los algoritmos: cómo la tecnología cambió nuestra forma de ver historias.",
                Content = "El cine ya no es solo luz en una pantalla de tela. El streaming y el CGI han democratizado el arte, pero también han planteado nuevos retos para la narrativa tradicional. " + longContent,
                CoverImageUrl = "https://images.unsplash.com/photo-1485846234645-a62644f84728?auto=format&fit=crop&q=80&w=1200",
                Status = PostStatus.Published, PublishedAt = DateTime.UtcNow.AddHours(-48),
                Tags = new List<TagType> { TagType.Arte, TagType.Cultura, TagType.Historia }
            },
            new BlogPost {
                Id = Guid.NewGuid(), AuthorId = authorId, Title = "Guía de Programación en Rust", Slug = "guia-programacion-rust",
                Summary = "Por qué este lenguaje está dominando la ingeniería de sistemas moderna.",
                Content = "Rust ofrece seguridad de memoria sin un recolector de basura. Es el lenguaje preferido por quienes buscan el máximo rendimiento con la menor cantidad de errores en tiempo de ejecución. " + longContent,
                CoverImageUrl = "https://images.unsplash.com/photo-1515879218367-8466d910aaa4?auto=format&fit=crop&q=80&w=1200",
                Status = PostStatus.Published, PublishedAt = DateTime.UtcNow.AddHours(-60),
                Tags = new List<TagType> { TagType.Programación, TagType.Educación, TagType.Tecnología }
            },
            new BlogPost {
                Id = Guid.NewGuid(), AuthorId = adminId, Title = "Mindfulness: Calma en el Caos", Slug = "mindfulness-calma-caos",
                Summary = "Técnicas milenarias para sobrevivir a la era de la distracción digital.",
                Content = "Estar presente es hoy un acto de rebelión. La meditación consciente no es vaciar la mente, sino observar el flujo sin juzgarlo, recuperando nuestra atención fragmentada por las pantallas. " + longContent,
                CoverImageUrl = "https://images.unsplash.com/photo-1506126613408-eca07ce68773?auto=format&fit=crop&q=80&w=1200",
                Status = PostStatus.Published, PublishedAt = DateTime.UtcNow.AddHours(-72),
                Tags = new List<TagType> { TagType.Salud, TagType.EstiloDeVida, TagType.Cultura }
            },
            new BlogPost {
                Id = Guid.NewGuid(), AuthorId = authorId, Title = "Historia Olvidada de Civilizaciones", Slug = "historia-olvidada-civilizaciones",
                Summary = "Descubriendo los imperios que el tiempo intentó borrar de los libros.",
                Content = "Desde las ciudades enterradas de Asia Central hasta los reinos perdidos del Amazonas, la arqueología moderna está reescribiendo lo que sabemos sobre nuestro pasado común. " + longContent,
                CoverImageUrl = "https://images.unsplash.com/photo-1518709268805-4e9042af9f23?auto=format&fit=crop&q=80&w=1200",
                Status = PostStatus.Published, PublishedAt = DateTime.UtcNow.AddHours(-84),
                Tags = new List<TagType> { TagType.Historia, TagType.Cultura, TagType.Educación }
            },
            new BlogPost {
                Id = Guid.NewGuid(), AuthorId = adminId, Title = "Inicia tu Propio Negocio Digital", Slug = "inicia-negocio-digital",
                Summary = "Pasos prácticos para pasar de una idea a una empresa rentable en la web.",
                Content = "Emprender nunca ha sido tan accesible. Con un portafolio sólido, una propuesta de valor clara y el uso de herramientas 'no-code', cualquiera puede lanzar su MVP hoy mismo. " + longContent,
                CoverImageUrl = "https://images.unsplash.com/photo-1519389950473-47ba0277781c?auto=format&fit=crop&q=80&w=1200",
                Status = PostStatus.Published, PublishedAt = DateTime.UtcNow.AddHours(-96),
                Tags = new List<TagType> { TagType.Negocios, TagType.Productividad, TagType.Tecnología }
            },
            new BlogPost {
                Id = Guid.NewGuid(), AuthorId = authorId, Title = "La Ciencia Detrás del Sueño", Slug = "ciencia-detras-del-sueno",
                Summary = "¿Por qué dormimos realmente y cómo afecta a nuestro cerebro?",
                Content = "El sueño no es un estado pasivo, sino un periodo crítico de limpieza neuronal y consolidación de la memoria. Optimizar tu higiene del sueño es el mejor biohack disponible. " + longContent,
                CoverImageUrl = "https://images.unsplash.com/photo-1541781774459-bb2af2f05b55?auto=format&fit=crop&q=80&w=1200",
                Status = PostStatus.Published, PublishedAt = DateTime.UtcNow.AddHours(-108),
                Tags = new List<TagType> { TagType.Ciencia, TagType.Salud, TagType.EstiloDeVida }
            },
            new BlogPost {
                Id = Guid.NewGuid(), AuthorId = adminId, Title = "Arte Callejero en Berlín", Slug = "arte-callejero-berlin",
                Summary = "Un paseo visual por los murales más icónicos de la capital alemana.",
                Content = "Berlín es un museo al aire libre. La East Side Gallery no es solo cemento pintado; es el eco de una ciudad que se reencontró a sí misma a través de la expresión visual y la libertad. " + longContent,
                CoverImageUrl = "https://images.unsplash.com/photo-1513151233558-d860c5398176?auto=format&fit=crop&q=80&w=1200",
                Status = PostStatus.Published, PublishedAt = DateTime.UtcNow.AddHours(-120),
                Tags = new List<TagType> { TagType.Arte, TagType.Viajes, TagType.Cultura }
            }
        };

        foreach (var p in uniquePosts)
        {
            await context.BlogPosts.AddAsync(p);
            
            // Add a notification for some posts
            if (context.BlogPosts.Count() % 4 == 0)
            {
                await context.Notifications.AddAsync(new Notification
                {
                    UserId = readerId,
                    Type = NotificationType.System,
                    Title = "Nueva Historia Publicada",
                    Message = $"'{p.Title}' ya está disponible. ¡Échale un vistazo!",
                    LinkUrl = $"#/post/{p.Id}",
                    CreatedAt = DateTime.UtcNow
                });
            }
        }

        await context.SaveChangesAsync();

        // V18.1: Neutral Seeded Likes - Using random GUIDs to pump counts WITHOUT affecting accounts
        var allPosts = await context.BlogPosts.ToListAsync();
        var random = new Random();

        foreach (var post in allPosts)
        {
            // Each post gets 5-15 initial "anonymous" likes for vibrancy
            int numLikes = random.Next(5, 16);
            var anonymousLikers = new HashSet<Guid>();
            
            while (anonymousLikers.Count < numLikes)
            {
                anonymousLikers.Add(Guid.NewGuid());
            }

            foreach (var anonymId in anonymousLikers)
            {
                await context.Reactions.AddAsync(new Reaction
                {
                    UserId = anonymId,
                    TargetId = post.Id,
                    TargetType = ReactionTargetType.Post,
                    Type = ReactionType.Like
                });
            }
        }

        await context.SaveChangesAsync();
    }
}
