using Microsoft.EntityFrameworkCore;
using AdopcionWeb.Data;

var builder = WebApplication.CreateBuilder(args);

// Leer provider/env (Render usará Postgres)
var provider = Environment.GetEnvironmentVariable("DB_PROVIDER") 
               ?? builder.Configuration["DB_PROVIDER"] 
               ?? "Sqlite";
var conn = Environment.GetEnvironmentVariable("DB_CONNECTION") 
           ?? builder.Configuration.GetConnectionString("Default");

builder.Services.AddDbContext<AppDbContext>(opt =>
{
    if (provider.Equals("Postgres", StringComparison.OrdinalIgnoreCase))
        opt.UseNpgsql(conn);
    else
        opt.UseSqlite(conn);
});

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Aplicar migraciones automáticamente
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
