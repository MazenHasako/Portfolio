using Filmbewertung.Models;
using Microsoft.EntityFrameworkCore;

namespace Filmbewertung
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // Datenbankkontext für Dependency Injection registrieren
            builder.Services.AddDbContext<NetdbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection")));

            var app = builder.Build();
            // Datenbank beim ersten Programmstart erstellen
            using (var scope = app.Services.CreateScope())
            {
                var context = scope.ServiceProvider
                    .GetRequiredService<NetdbContext>();

                context.Database.EnsureCreated();
                // Beispieldaten hinzufügen, wenn noch keine Filme vorhanden sind
                if (!context.Films.Any())
                {
                    context.Films.AddRange(
                        new Film { Titel = "Interstellar" },
                        new Film { Titel = "Inception" },
                        new Film { Titel = "The Dark Knight" },
                        new Film { Titel = "Gladiator" },
                        new Film { Titel = "The Matrix" },
                        new Film { Titel = "Avatar" }
                    );

                    context.SaveChanges();
                }
            }

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
            }
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
