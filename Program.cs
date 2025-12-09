using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using BanqueApp.Data;
using BanqueApp.Interfaces;
using BanqueApp.Repositories;
using BanqueApp.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// EF InMemory
builder.Services.AddDbContext<AppDbContext>(opt => opt.UseInMemoryDatabase("BanqueDB"));

// Repositories
builder.Services.AddScoped<ICompteRepository, CompteRepository>();
builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();

// Services
builder.Services.AddScoped<ICompteService, CompteService>();
builder.Services.AddScoped<ITransactionService, TransactionService>();
builder.Services.AddScoped<IStatService, StatService>();

var app = builder.Build();

// Ensure DB is seeded at startup and log available comptes for debugging
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var ctx = services.GetRequiredService<BanqueApp.Data.AppDbContext>();
        BanqueApp.Data.DatabaseSeeder.Seed(ctx);

        var comptes = ctx.Comptes.Select(c => c.Numero).ToList();
        System.Console.WriteLine("Seeded comptes: " + string.Join(", ", comptes));
    }
    catch (Exception ex)
    {
        System.Console.WriteLine("Error seeding DB: " + ex.Message);
    }
}

if (!app.Environment.IsDevelopment()) app.UseExceptionHandler("/Home/Error");

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Compte}/{action=Details}/{id?}"
);

app.Run();
