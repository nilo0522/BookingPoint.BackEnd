using HotelBooking.API;
using HotelBooking.API.Common.Extensions;
using HotelBooking.API.Common.Middleware;
using HotelBooking.API.Domain.DataSeed;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using QuestPDF.Infrastructure;
using Serilog;

QuestPDF.Settings.License = LicenseType.Community;

var builder = WebApplication.CreateBuilder(args);

// Serilog
builder.Host.UseSerilog((context, config) =>
    config.ReadFrom.Configuration(context.Configuration));

// ConfigureServices via Startup (mirrors LGU pattern)
var startup = new Startup(builder.Configuration);
startup.ConfigureServices(builder.Services);
builder.Services.AddAuthorization();

var app = builder.Build();

// Configure via Startup
startup.Configure(app, app.Environment);

// Middleware pipeline
app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();
app.MapControllers();

// Apply migrations + seed data in development
if (app.Environment.IsDevelopment())
{
    await app.ApplyMigrationsAsync();

    using var scope = app.Services.CreateScope();
    var services = scope.ServiceProvider;
    await Seed.InitializeAsync(
        services.GetRequiredService<AppDbContext>(),
        services.GetRequiredService<RoleManager<ApplicationRole>>(),
        services.GetRequiredService<UserManager<ApplicationUser>>());
}

app.Run();
