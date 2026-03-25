using HotelBooking.API.Common.Behaviors;
using HotelBooking.API.Services;
using FluentValidation;
using MediatR;

namespace HotelBooking.API.Configurations.Registrar;

public sealed class MediatorRegistrar : IRegistrar
{
    public void RegisterServices(
        IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(
                typeof(Program).Assembly));

        services.AddTransient(
            typeof(IPipelineBehavior<,>),
            typeof(ValidationBehavior<,>));

        services.AddTransient(
            typeof(IPipelineBehavior<,>),
            typeof(LoggingBehavior<,>));

        services.AddValidatorsFromAssembly(
            typeof(Program).Assembly);
    }
}
