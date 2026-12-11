using BFAI.Api.Data;
using BFAI.Api.Hubs;
using BFAI.Contracts;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// OpenTelemetry, health checks and service discovery; shows up in the Aspire dashboard locally.
builder.AddServiceDefaults();

// Azure SQL free offer. Connection string lives in user secrets locally and App Service config in Azure.
builder.Services.AddDbContext<BfaiDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Bfai")));

// SignalR is hosted in this app (not Azure SignalR Service) to avoid the free tier's 20,000 messages a day cap.
builder.Services.AddSignalR();

// TODO(auth): validate Google ID tokens (authority https://accounts.google.com) and check the email allowlist
// in configuration "Auth:AllowedEmails". The Pi agent authenticates with its own device key.

builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy
    .WithOrigins(builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? [])
    .AllowAnyHeader()
    .AllowAnyMethod()
    .AllowCredentials()));

var app = builder.Build();

app.UseCors();

app.MapDefaultEndpoints();

app.MapGet("/api/batches", async (BfaiDbContext db) =>
    await db.Batches.OrderByDescending(b => b.StartedAt).Take(50).ToListAsync());

app.MapHub<BrewHub>(BrewHubContract.Route);

app.Run();
