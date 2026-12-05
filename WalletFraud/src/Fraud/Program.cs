using Fraud.Data;
using Fraud.Dtos;
using Fraud.Repositories;
using Fraud.Services;
using Fraud.Consumers;
using MassTransit;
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
            builder.Services.AddScoped<FraudEvaluator>();

            builder.Services.AddMassTransit(x =>
            {
                x.AddConsumer<TransactionCreatedConsumer>();

                x.SetEndpointNameFormatter(new KebabCaseEndpointNameFormatter("fraud", false));

                x.UsingRabbitMq((ctx, cfg) =>
                {
                    cfg.Host(builder.Configuration["RabbitMq:Host"], "/", h =>
                    {
                        h.Username(builder.Configuration["RabbitMq:User"]!);
                        h.Password(builder.Configuration["RabbitMq:Password"]!);
                    });
                    cfg.UseMessageRetry(r => r.Interval(3, TimeSpan.FromSeconds(5)));
                    cfg.ConfigureEndpoints(ctx);
                });
            });
            var app = builder.Build();

            // Configure the HTTP request pipeline.

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
