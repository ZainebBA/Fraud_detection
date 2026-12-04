using Fraud.Data;
using Fraud.Dtos;
using Fraud.Repositories;
using Microsoft.EntityFrameworkCore;
namespace Fraud
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            Console.WriteLine("CS = " + builder.Configuration.GetConnectionString("Default"));

            builder.Services.AddControllers();
            builder.Services.AddAutoMapper(typeof(MappingProfile));
            builder.Services.AddScoped<DbContext>(sp => sp.GetRequiredService<FraudDbContext>());
            builder.Services.AddDbContext<FraudDbContext>(o =>o.UseSqlServer(builder.Configuration.GetConnectionString("Default")));
            builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            var app = builder.Build();

            // Configure the HTTP request pipeline.

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
