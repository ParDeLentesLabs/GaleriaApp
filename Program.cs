using Microsoft.EntityFrameworkCore;
using Galeria.App.Data;
using Galeria.App.Data.Repositories;
using Galeria.App.Services;
using Galeria.App.Services.Interfaces;
using Galeria.App.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// DbContext configuration
builder.Services.AddDbContext<GaleriaDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

// Repositories
builder.Services.AddScoped<IPisoRepository, PisoRepository>();
builder.Services.AddScoped<IPadronRepository, PadronRepository>();
builder.Services.AddScoped<ICtaCteRepository, CtaCteRepository>();
builder.Services.AddScoped<IMovimientoRepository, MovimientoRepository>();
builder.Services.AddScoped<IComprobanteRepository, ComprobanteRepository>();

// Services
builder.Services.AddScoped<IPisoService, PisoService>();
builder.Services.AddScoped<IPadronService, PadronService>();
builder.Services.AddScoped<IPadronReporteService, PadronReporteService>();
builder.Services.AddSingleton<UserContextService>();

builder.Services.AddControllers();

// Agregar soporte para Razor Pages y MVC
builder.Services.AddRazorPages();
builder.Services.AddControllersWithViews();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// CORS para desarrollo
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder => builder.AllowAnyOrigin()
                         .AllowAnyMethod()
                         .AllowAnyHeader());
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseCors("AllowAll");
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllers();
app.MapRazorPages();

// Redirigir raíz a la página principal
app.MapGet("/", () => Results.Redirect("/Pisos/Index"));

// Health check
app.MapGet("/health", () => Results.Ok(new { status = "Healthy", timestamp = DateTime.UtcNow }));

app.Run();
