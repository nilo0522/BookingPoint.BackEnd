namespace HotelBooking.API.Configurations;

public interface IRegistrar
{
    void RegisterServices(
        IServiceCollection services,
        IConfiguration configuration);
}
