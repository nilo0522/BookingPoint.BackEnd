namespace HotelBooking.API.Configurations;

public static class IRegistrarExtensions
{
    public static void InstallerServicesInAssembly(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var installers = typeof(Program).Assembly
            .ExportedTypes
            .Where(t =>
                typeof(IRegistrar).IsAssignableFrom(t)
                && !t.IsInterface
                && !t.IsAbstract)
            .Select(Activator.CreateInstance)
            .Cast<IRegistrar>()
            .ToList();

        installers.ForEach(i =>
            i.RegisterServices(services, configuration));
    }
}
