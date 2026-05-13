using System.Text;
using System.Threading.RateLimiting;
using Crm.Api.Realtime;
using Crm.Application.Ai;
using Crm.Application.Auth;
using Crm.Application.Billing;
using Crm.Application.Collaboration;
using Crm.Application.Crm;
using Crm.Application.Dashboard;
using Crm.Application.Documents;
using Crm.Application.Abstractions;
using Crm.Infrastructure;
using Crm.Infrastructure.Auth;
using Crm.Infrastructure.Billing;
using Crm.Infrastructure.Persistence;
using Hangfire;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Prometheus;
using Serilog;
using Stripe;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, logger) => logger
    .ReadFrom.Configuration(context.Configuration)
    .WriteTo.Console());

builder.Services.AddMediatR(config => config.RegisterServicesFromAssemblyContaining<RegisterCompanyCommand>());
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddSignalR();
builder.Services.AddCors(options =>
{
    options.AddPolicy("web", policy => policy
        .WithOrigins(builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? ["http://localhost:4200"])
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials());
});

builder.Services.AddRateLimiter(options =>
{
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.User.Identity?.Name ?? context.Connection.RemoteIpAddress?.ToString() ?? "anonymous",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 120,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 20
            }));
});

var jwt = builder.Configuration.GetSection("Jwt").Get<JwtOptions>() ?? new JwtOptions();
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = jwt.Issuer,
            ValidAudience = jwt.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SigningKey)),
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("TenantAdmin", policy => policy.RequireRole("Owner", "Admin"));
    options.AddPolicy("SalesUser", policy => policy.RequireRole("Owner", "Admin", "Sales"));
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services
    .AddHealthChecks()
    .AddNpgSql(builder.Configuration.GetConnectionString("Postgres")!)
    .AddRedis(builder.Configuration.GetConnectionString("Redis")!);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await db.Database.EnsureCreatedAsync();
}

app.UseSerilogRequestLogging();
app.UseMetricServer();
app.UseHttpMetrics();
app.UseSwagger();
app.UseSwaggerUI();
app.UseCors("web");
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/health");
app.MapHangfireDashboard("/jobs").RequireAuthorization("TenantAdmin");
app.MapHub<NotificationsHub>("/hubs/notifications");

var auth = app.MapGroup("/api/auth").WithTags("Auth");
auth.MapPost("/register-company", async (RegisterCompanyCommand command, ISender sender, CancellationToken cancellationToken) =>
    Results.Ok(await sender.Send(command, cancellationToken)));
auth.MapPost("/login", async (LoginCommand command, ISender sender, CancellationToken cancellationToken) =>
    Results.Ok(await sender.Send(command, cancellationToken)));
auth.MapPost("/refresh", async (RefreshTokenCommand command, ISender sender, CancellationToken cancellationToken) =>
    Results.Ok(await sender.Send(command, cancellationToken)));
auth.MapPost("/google", async (GoogleOAuthLoginCommand command, ISender sender, CancellationToken cancellationToken) =>
    Results.Ok(await sender.Send(command, cancellationToken)));
auth.MapPost("/mfa/enable", async (ISender sender, CancellationToken cancellationToken) =>
    Results.Ok(await sender.Send(new EnableMfaCommand(), cancellationToken))).RequireAuthorization();

var customers = app.MapGroup("/api/customers").RequireAuthorization("SalesUser").WithTags("CRM");
customers.MapGet("/", async (string? search, ISender sender, CancellationToken cancellationToken) =>
    Results.Ok(await sender.Send(new GetCustomersQuery(search), cancellationToken)));
customers.MapPost("/", async (CreateCustomerCommand command, ISender sender, CancellationToken cancellationToken) =>
    Results.Created("/api/customers", await sender.Send(command, cancellationToken)));
customers.MapPost("/{customerId:guid}/notes", async (Guid customerId, CreateNoteRequest request, ISender sender, CancellationToken cancellationToken) =>
    Results.Created($"/api/customers/{customerId}/notes", await sender.Send(new CreateCustomerNoteCommand(customerId, request.Body), cancellationToken)));

var ai = app.MapGroup("/api/ai").RequireAuthorization("SalesUser").WithTags("AI");
ai.MapPost("/lead-score", async (ScoreLeadCommand command, ISender sender, CancellationToken cancellationToken) =>
    Results.Ok(await sender.Send(command, cancellationToken)));

var billing = app.MapGroup("/api/billing").RequireAuthorization("TenantAdmin").WithTags("Billing");
billing.MapPost("/checkout", async (CreateCheckoutCommand command, ISender sender, CancellationToken cancellationToken) =>
    Results.Ok(await sender.Send(command, cancellationToken)));

var dashboard = app.MapGroup("/api/dashboard").RequireAuthorization("SalesUser").WithTags("Dashboard");
dashboard.MapGet("/summary", async (ISender sender, CancellationToken cancellationToken) =>
    Results.Ok(await sender.Send(new GetDashboardSummaryQuery(), cancellationToken)));

var collaboration = app.MapGroup("/api/collaboration").RequireAuthorization("SalesUser").WithTags("Collaboration");
collaboration.MapPost("/messages", async (
    SendTeamMessageCommand command,
    ISender sender,
    ICurrentTenant currentTenant,
    Microsoft.AspNetCore.SignalR.IHubContext<NotificationsHub> hubContext,
    CancellationToken cancellationToken) =>
{
    var message = await sender.Send(command, cancellationToken);
    await hubContext.Clients.Group($"tenant:{currentTenant.TenantId}").SendAsync("teamMessage", message, cancellationToken);
    return Results.Created("/api/collaboration/messages", message);
});

var documents = app.MapGroup("/api/documents").RequireAuthorization("SalesUser").WithTags("Documents");
documents.MapPost("/upload-ticket", async (CreateDocumentUploadCommand command, ISender sender, CancellationToken cancellationToken) =>
    Results.Ok(await sender.Send(command, cancellationToken)));

app.MapPost("/api/stripe/webhook", async (HttpRequest request, ApplicationDbContext db, IConfiguration configuration, CancellationToken cancellationToken) =>
{
    using var reader = new StreamReader(request.Body);
    var json = await reader.ReadToEndAsync(cancellationToken);
    var stripeEvent = EventUtility.ConstructEvent(json, request.Headers["Stripe-Signature"], configuration["Stripe:WebhookSecret"]);

    if (stripeEvent.Type is "checkout.session.completed" && stripeEvent.Data.Object is Stripe.Checkout.Session session)
    {
        var tenantId = Guid.Parse(session.Metadata["tenantId"]);
        var tenant = await db.Tenants.SingleAsync(x => x.Id == tenantId, cancellationToken);
        tenant.ActivateSubscription(session.CustomerId, session.SubscriptionId, session.Metadata["planCode"]);
        await db.SaveChangesAsync(cancellationToken);
    }

    if (stripeEvent.Type is "customer.subscription.deleted" && stripeEvent.Data.Object is Subscription subscription)
    {
        var tenant = await db.Tenants.SingleOrDefaultAsync(x => x.StripeSubscriptionId == subscription.Id, cancellationToken);
        tenant?.CancelSubscription();
        await db.SaveChangesAsync(cancellationToken);
    }

    return Results.Ok();
}).WithTags("Stripe");

RecurringJob.AddOrUpdate("daily-report-dispatch", () => Console.WriteLine("Dispatch daily tenant reports"), Cron.Daily);
RecurringJob.AddOrUpdate("subscription-sync", () => Console.WriteLine("Sync subscription state"), Cron.Hourly);

app.Run();

public sealed record CreateNoteRequest(string Body);
