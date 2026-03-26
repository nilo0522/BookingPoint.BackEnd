using HotelBooking.API.Configurations;
using HotelBooking.API.Services.ICorePayments;
using HotelBooking.API.Services.ICorePayments.Interfaces;
using System.Globalization;

namespace HotelBooking.API;

public class Startup
{
    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    public IConfiguration Configuration { get; }

    public virtual void ConfigureServices(IServiceCollection services)
    {
        var allowedOrigins = Configuration
            .GetSection("AllowedOrigins")
            .Get<string[]>() ?? ["http://localhost:3000", "http://localhost:3001"];

        services.AddCors(options =>
        {
            options.AddPolicy("ClientApp", policy =>
            {
                policy
                    .WithOrigins(allowedOrigins)
                    .AllowAnyMethod()
                    .AllowAnyHeader()
                    .AllowCredentials();
            });
        });

        services.AddHttpContextAccessor();
        services.InstallerServicesInAssembly(Configuration);
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        var culture = CultureInfo.CreateSpecificCulture("en-PH");
        culture.DateTimeFormat.ShortDatePattern = "MM/dd/yyyy";
        CultureInfo.DefaultThreadCurrentCulture = culture;

        app.UseCors("ClientApp");
    }
}
