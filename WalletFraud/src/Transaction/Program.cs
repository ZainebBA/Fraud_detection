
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

            // 1) Database
            builder.Services.AddDbContext<TransactionDbContext>(o =>
                o.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

            // 2) Repository
            builder.Services.AddScoped<DbContext>(sp =>
                sp.GetRequiredService<TransactionDbContext>());
            builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

            // 3) HttpClient
            builder.Services.AddHttpClient<IAccountClient, AccountClient>(c =>
            {
                c.BaseAddress = new Uri(builder.Configuration["Services:Account"]!);
                c.Timeout = TimeSpan.FromSeconds(5);
            });

            // 4) RabbitMQ / MassTransit
            builder.Services.AddMassTransit(x =>
            {
                x.AddConsumer<TransactionApprovedConsumer>();
                x.AddConsumer<TransactionBlockedConsumer>();

                x.SetEndpointNameFormatter(new KebabCaseEndpointNameFormatter("transaction", false));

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
                    app.Logger.LogWarning(
                        "Base indisponible (essai {Attempt}/10) : {Message}",
                        attempt, ex.Message);

                    await Task.Delay(TimeSpan.FromSeconds(3));
                }
            }
        }
    }
}
