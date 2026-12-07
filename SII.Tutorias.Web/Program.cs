using Microsoft.EntityFrameworkCore;
using SII.Tutorias.Web.Models;
using SII.Tutorias.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Configuración de Entity Framework Core con SQL Server Local (LocalDB).
builder.Services.AddDbContext<TutoriasDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<IExportacionTutoradosService, ExportacionTutoradosService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Ruta inicial al módulo de Asignación de Tutores
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=AsignacionTutores}/{action=Index}/{id?}");

app.Run();