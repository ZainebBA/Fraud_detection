using ApiGateway.Data;
using ApiGateway.Models;
using ApiGateway.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

namespace ApiGateway
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();

            // 1) Base de données des utilisateurs
            builder.Services.AddDbContext<AuthDbContext>(o =>
                o.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

            // 2) Identity (utilisateurs + rôles)
            builder.Services.AddIdentityCore<ApplicationUser>()
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<AuthDbContext>();

            builder.Services.AddScoped<ITokenService, TokenService>();

            // 3) Vérification du JWT
            var jwt = builder.Configuration.GetSection("Jwt");
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(o =>
                {
                    o.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = jwt["Issuer"],
                        ValidateAudience = true,
                        ValidAudience = jwt["Audience"],
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!)),
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.Zero,
                        RoleClaimType = ClaimTypes.Role,
                        NameClaimType = ClaimTypes.NameIdentifier
                    };
                });

            // 4) Les politiques par rôle (utilisées dans appsettings.json)
            builder.Services.AddAuthorization(o =>
            {
                o.AddPolicy("ClientOnly", p => p.RequireRole("Client"));
                o.AddPolicy("ClientOuAdmin", p => p.RequireRole("Client", "Admin"));
                o.AddPolicy("AnalysteOnly", p => p.RequireRole("Analyste"));
                o.AddPolicy("AdminOnly", p => p.RequireRole("Admin"));
            });

            // 5) YARP : routes lues dans appsettings.json
            builder.Services.AddReverseProxy()
                .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

            // 6) CORS : autoriser le front (ajoutez le port de votre front)
            builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
                p.WithOrigins("http://localhost:4200", "http://localhost:3000", "http://localhost:5173")
                 .AllowAnyHeader()
                 .AllowAnyMethod()));

            var app = builder.Build();

            // Au démarrage : appliquer les migrations puis créer rôles et comptes de test
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<AuthDbContext>();
                await db.Database.MigrateAsync();
                await IdentitySeeder.SeedAsync(scope.ServiceProvider);
            }

            app.UseCors();
            app.UseAuthentication();   // 1) qui es-tu ?
            app.UseAuthorization();    // 2) as-tu le droit ?

            app.MapControllers();      // /auth/register, /auth/login, /auth/me
            app.MapReverseProxy();     // le routage vers les services

            app.Run();
        }
    }
}
