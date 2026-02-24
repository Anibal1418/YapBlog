using Microsoft.EntityFrameworkCore;
using YapBlogApi.Data;
using YapBlogApi.Repositories;
using YapBlogApi.Services;

/**
 * CONFIGURACIÓN GLOBAL DEL BACKEND 
 * Propósito: Punto de entrada de la aplicación donde se configuran los servicios y el pipeline de HTTP.
 */
var builder = WebApplication.CreateBuilder(args);

// --- Registro de Servicios en el Contenedor de Dependencias ---

// Habilita el soporte para controladores de API.
builder.Services.AddControllers();

// Generación de documentación de API mediante Swagger/OpenAPI.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

/**
 * CONFIGURACIÓN DE BASE DE DATOS
 * Uso Database In-Memory 
 */
builder.Services.AddDbContext<YapBlogDbContext>(options =>
    options.UseInMemoryDatabase("YapBlogDb"));

/**
 * REGISTRO DE REPOSITORIOS (Arquitectura de Capas)
 * Propósito: Separar la lógica de acceso a datos de los controladores.
 */
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IBlogPostRepository, BlogPostRepository>();
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
builder.Services.AddScoped<IBookmarkRepository, BookmarkRepository>();
// Repositorio Genérico para operaciones CRUD estándar.
builder.Services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));

/**
 * REGISTRO DE SERVICIOS ADICIONALES
 * Servicios de lógica de notificaciones.
 */
builder.Services.AddScoped<INotificationService, NotificationService>();

var app = builder.Build();

/**
 * SIEMBRA DE DATOS INICIAL (Data Seeding)
 * Propósito: Rellenar la base de datos con autores, lectores y posts de ejemplo al arrancar.
 */
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<YapBlogDbContext>();
    await DataSeeder.SeedAsync(context);
}

// --- Configuración del Pipeline de Solicitudes HTTP ---

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(); // Habilita la interfaz visual de Swagger para probar la API.
}

app.UseHttpsRedirection();

/**
 * SERVIDOR DE ARCHIVOS ESTÁTICOS
 * Propósito: Servir el frontend (index.html, app.js) desde la carpeta wwwroot.
 */
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthorization();

// Mapea las rutas de los controladores (ej. /api/posts).
app.MapControllers();

app.Run();
