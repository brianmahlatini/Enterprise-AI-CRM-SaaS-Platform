using Crm.Application.Abstractions;
using Crm.Infrastructure.Ai;
using Crm.Infrastructure.Auth;
using Crm.Infrastructure.Billing;
using Crm.Infrastructure.Cache;
using Crm.Infrastructure.Files;
using Crm.Infrastructure.Messaging;
using Crm.Infrastructure.Persistence;
using Crm.Infrastructure.Tenancy;
using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using Stripe;

namespace Crm.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtOptions>(configuration.GetSection("Jwt"));
        services.Configure<OpenAiOptions>(configuration.GetSection("OpenAI"));
        services.Configure<StripeBillingOptions>(configuration.GetSection("Stripe"));
        services.Configure<S3StorageOptions>(configuration.GetSection("AWS:S3"));

        var connectionString = configuration.GetConnectionString("Postgres");
        services.AddDbContext<ApplicationDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentTenant, HeaderCurrentTenant>();
        services.AddScoped<ICurrentUser, HttpCurrentUser>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IBillingService, StripeBillingService>();
        services.AddScoped<IFileStorage, S3FileStorage>();
        services.AddScoped<IDashboardCache, RedisDashboardCache>();
        services.AddSingleton<IEventBus, RabbitMqEventBus>();
        services.AddHttpClient<IAiAssistant, OpenAiAssistant>();

        services.AddSingleton<IConnectionMultiplexer>(_ =>
            ConnectionMultiplexer.Connect(configuration.GetConnectionString("Redis") ?? "localhost:6379"));

        services.AddHangfire(config => config.UsePostgreSqlStorage(options =>
        {
            options.UseNpgsqlConnection(connectionString);
        }));
        services.AddHangfireServer();

        StripeConfiguration.ApiKey = configuration["Stripe:SecretKey"];

        return services;
    }
}
