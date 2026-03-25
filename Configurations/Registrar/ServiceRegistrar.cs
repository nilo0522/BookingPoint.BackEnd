using HotelBooking.API.Common.Abstractions;
using HotelBooking.API.Common.Time;
using HotelBooking.API.Services.AuthServices;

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
    }
}
