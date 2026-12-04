using MassTransit;
using Microsoft.EntityFrameworkCore;
using TransactionService.Consumers;
using TransactionService.Data;
using TransactionService.Repositories;
using TransactionService.Services;

namespace TransactionService
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // 1) La base de données (une base par service)
            builder.Services.AddDbContext<TransactionDbContext>(o =>
                o.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

            // 2) Le repository
            builder.Services.AddScoped<DbContext>(sp => sp.GetRequiredService<TransactionDbContext>());
            builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

            // 3) HttpClient typé vers le service Account (avec Timeout)
            builder.Services.AddHttpClient<IAccountClient, AccountClient>(c =>
            {
                c.BaseAddress = new Uri(builder.Configuration["Services:Account"]!);
                c.Timeout = TimeSpan.FromSeconds(5);
            });

            // 4) RabbitMQ / MassTransit
            builder.Services.AddMassTransit(x =>
            {
                // Préfixe "transaction" : évite que nos files portent le même nom que celles d'Account
                // (Account a aussi un TransactionApprovedConsumer -> sinon les messages seraient partagés).
                x.SetEndpointNameFormatter(new KebabCaseEndpointNameFormatter("transaction", false));

                x.AddConsumer<TransactionApprovedConsumer>();
                x.AddConsumer<TransactionBlockedConsumer>();

                x.UsingRabbitMq((ctx, cfg) =>
                {
                    cfg.Host(builder.Configuration["RabbitMq:Host"], "/", h =>
                    {
                        h.Username(builder.Configuration["RabbitMq:User"]!);
                        h.Password(builder.Configuration["RabbitMq:Password"]!);
                    });
                    cfg.ConfigureEndpoints(ctx);   // crée automatiquement des files durables
                });
            });

            var app = builder.Build();

            // Applique les migrations au démarrage (avec essais : SQL Server peut démarrer lentement dans Docker)
            await MigrateWithRetryAsync(app);

            app.UseSwagger();
            app.UseSwaggerUI();
            app.MapControllers();

            await app.RunAsync();
        }

        private static async Task MigrateWithRetryAsync(WebApplication app)
        {
            for (var attempt = 1; attempt <= 10; attempt++)
            {
                try
                {
                    using var scope = app.Services.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<TransactionDbContext>();
                    await db.Database.MigrateAsync();
                    return;
                }
                catch (Exception ex) when (attempt < 10)
                {
                    app.Logger.LogWarning("Base indisponible (essai {Attempt}/10) : {Message}", attempt, ex.Message);
                    await Task.Delay(TimeSpan.FromSeconds(3));
                }
            }
        }
    }
}
