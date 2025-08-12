using Microsoft.EntityFrameworkCore;
using SistemaFacturacion.Models.DB;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configura el DbContext con la cadena de conexión de Web.config
builder.Services.AddDbContext<DbsistemaVentaContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Server=DESKTOP-IEUUFT9; Database=DBSISTEMA_VENTA; Trusted_Connection=True; TrustServerCertificate=True;")));

var app = builder.Build();

//Configuracion del paquete Rotative.AspNetCore (para agregar pdf)
//var env = app.Environment;
//Rotativa.AspNetCore.RotativaConfiguration.Setup(env.WebRootPath);

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
