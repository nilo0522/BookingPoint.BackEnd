using HotelBooking.API.Common.Abstractions;
using HotelBooking.API.Common.Time;
using HotelBooking.API.Services.AuthServices;
using HotelBooking.API.Services.ICorePayments.Interfaces;
using HotelBooking.API.Services.ICorePayments;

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
        services.AddScoped<IPaymentService, ICOREPaymentService>();
    }
}
