using HotelBooking.API.Common.Abstractions;
using HotelBooking.API.Common.Time;
using HotelBooking.API.Models.Settings;
using HotelBooking.API.Services;
using HotelBooking.API.Services.AuditServices;
using HotelBooking.API.Services.AuthServices;
using HotelBooking.API.Services.ICorePayments;
using HotelBooking.API.Services.NotificationServices;

namespace HotelBooking.API.Configurations.Registrar;

public sealed class ServiceRegistrar : IRegistrar
{
    public void RegisterServices(
        IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddControllers();
        services.AddEndpointsApiExplorer();

        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddHttpClient<IPaymentService, ICOREPaymentService>();
        services.AddScoped<INotificationService, EmailNotificationService>();
        services.AddScoped<IAuditService, AuditService>();

        // Azure Blob Storage
        services.Configure<BlobStorageSettings>(configuration.GetSection("BlobStorage"));
        services.AddScoped<IFileUploadService, FileUploadService>();
    }
}
