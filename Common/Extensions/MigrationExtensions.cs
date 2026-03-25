using HotelBooking.API.Domain.DatabaseContext;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Common.Extensions;

public static class MigrationExtensions
{
    public static async Task ApplyMigrationsAsync(
        this IApplicationBuilder app)
    {
        using var scope = app.ApplicationServices.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        await context.Database.MigrateAsync();
    }
}
