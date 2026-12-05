using Account.Api.Data;
using Account.Repositories;
using Account.Consumers;
using MassTransit;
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
            // Pour le RabbitMQ
            builder.Services.AddMassTransit(x =>
            {
                x.AddConsumer<TransactionApprovedConsumer>();
                x.AddConsumer<TransactionBlockedConsumer>();

                // IMPORTANT : préfixe propre à ce service
                x.SetEndpointNameFormatter(new KebabCaseEndpointNameFormatter("account", false));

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

            app.UseSwagger();
            app.UseSwaggerUI();
            app.MapControllers();

            app.Run();
        }
    }
}
