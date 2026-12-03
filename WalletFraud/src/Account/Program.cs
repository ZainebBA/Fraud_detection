using Account.Api.Data;
using Account.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Account
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // 1) La base de données
            builder.Services.AddDbContext<AccountDbContext>(o =>
                o.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

            // 2) Le repository (une fois pour toutes les entités)
            builder.Services.AddScoped<DbContext>(sp => sp.GetRequiredService<AccountDbContext>());
            builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

            var app = builder.Build();

            app.UseSwagger();
            app.UseSwaggerUI();
            app.MapControllers();

            app.Run();
        }
    }
}
