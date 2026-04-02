using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Domain.DataSeed;

public static class Seed
{
    public static async Task InitializeAsync(
        AppDbContext context,
        RoleManager<ApplicationRole> roleManager,
        UserManager<ApplicationUser> userManager)
    {
        await SeedRolesAsync(roleManager);
        await SeedAdminUserAsync(userManager);
        await SeedRoomTypesAsync(context);
        await SeedHotelAndRoomsAsync(context);
        await context.SaveChangesAsync();
    }

    private static async Task SeedRolesAsync(
        RoleManager<ApplicationRole> roleManager)
    {
        var roles = Enum.GetValues<UserRole>()
            .Select(r => r.ToString());

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(
                    new ApplicationRole { Name = role });
        }
    }

    private static async Task SeedAdminUserAsync(
        UserManager<ApplicationUser> userManager)
    {
        await CreateUserIfNotExists(
            userManager,
            email:     "admin@maxandrea.com",
            firstName: "System",
            lastName:  "Admin",
            password:  "Admin@2026!",
            role:      UserRole.Admin);

        await CreateUserIfNotExists(
            userManager,
            email:     "frontdesk@maxandrea.com",
            firstName: "Front",
            lastName:  "Desk",
            password:  "FrontDesk@2026!",
            role:      UserRole.FrontDesk);

        await CreateUserIfNotExists(
            userManager,
            email:     "guest@maxandrea.com",
            firstName: "Test",
            lastName:  "Guest",
            password:  "Guest@2026!",
            role:      UserRole.Customer);
    }

    private static async Task CreateUserIfNotExists(
        UserManager<ApplicationUser> userManager,
        string email,
        string firstName,
        string lastName,
        string password,
        UserRole role)
    {
        if (await userManager.FindByEmailAsync(email) is not null)
            return;

        var user = new ApplicationUser
        {
            UserName      = email,
            Email         = email,
            FirstName     = firstName,
            LastName      = lastName,
            EmailConfirmed = true,
            CreatedAt     = DateTimeOffset.UtcNow
        };

        var result = await userManager.CreateAsync(user, password);

        if (result.Succeeded)
            await userManager.AddToRoleAsync(user, role.ToString());
    }

    private static async Task SeedRoomTypesAsync(AppDbContext context)
    {
        if (await context.RoomTypes.AnyAsync())
            return;

        var roomTypes = new List<RoomType>
        {
            new() { Name = "De Luxe",          Description = "Single/Double — standard de luxe room" },
            new() { Name = "Executive Deluxe",  Description = "Single/Double — executive de luxe room" },
            new() { Name = "Junior Suite",      Description = "Single/Double — spacious junior suite" },
            new() { Name = "Supreme Suite",     Description = "King-size bed with private balcony" },
        };

        await context.RoomTypes.AddRangeAsync(roomTypes);
        await context.SaveChangesAsync();
    }

    private static async Task SeedHotelAndRoomsAsync(AppDbContext context)
    {
        if (await context.Rooms.AnyAsync())
            return;

        // Ensure hotel exists
        var hotel = await context.Hotels.FirstOrDefaultAsync();
        if (hotel is null)
        {
            hotel = new Hotel
            {
                Name = "Maxandrea Hotel",
                Description = "An 8-storey hotel with 47 air-conditioned rooms in the heart of Cagayan de Oro City.",
                Address = "J.R. Borja cor. Aguinaldo St.",
                City = "Cagayan de Oro City",
                Country = "Philippines",
                StarRating = 3,
                Phone = "(088) 857-2244",
                Email = "reservations@maxandrea.com"
            };
            await context.Hotels.AddAsync(hotel);
            await context.SaveChangesAsync();
        }

        var roomTypes = await context.RoomTypes
            .ToDictionaryAsync(rt => rt.Name, rt => rt.Id);

        var rooms = new List<Room>();

        // ── De Luxe rooms (20 rooms: 201–210, 301–310) ──
        var dlImages = new[]
        {
            "https://images.unsplash.com/photo-1631049307264-da0ec9d70304?q=80&w=1200&auto=format&fit=crop",
            "https://images.unsplash.com/photo-1618773928121-c32242e63f39?q=80&w=1200&auto=format&fit=crop",
            "https://images.unsplash.com/photo-1565791380713-1756b9a05343?q=80&w=1200&auto=format&fit=crop",
        };
        for (var floor = 2; floor <= 3; floor++)
        {
            for (var num = 1; num <= 10; num++)
            {
                var roomNum = floor * 100 + num;
                rooms.Add(new Room
                {
                    HotelId = hotel.Id,
                    RoomTypeId = roomTypes["De Luxe"],
                    Name = $"Room {roomNum}",
                    Floor = $"{floor}F",
                    Description = "Spacious air-conditioned room with all the comforts of home, ideal for solo travelers and couples.",
                    PricePerNight = 2100,
                    MaxGuests = 2,
                    Status = RoomStatus.Available,
                    Images = dlImages.Select((url, i) => new RoomImage { Url = url, AltText = $"De Luxe Room {roomNum}", SortOrder = i + 1 }).ToList()
                });
            }
        }

        // ── Executive Deluxe rooms (12 rooms: 401–406, 501–506) ──
        var edImages = new[]
        {
            "https://images.unsplash.com/photo-1590490360182-c33d57733427?q=80&w=1200&auto=format&fit=crop",
            "https://images.unsplash.com/photo-1582719478250-c89cae4dc85b?q=80&w=1200&auto=format&fit=crop",
            "https://images.unsplash.com/photo-1584132967334-10e028bd69f7?q=80&w=1200&auto=format&fit=crop",
        };
        for (var floor = 4; floor <= 5; floor++)
        {
            for (var num = 1; num <= 6; num++)
            {
                var roomNum = floor * 100 + num;
                rooms.Add(new Room
                {
                    HotelId = hotel.Id,
                    RoomTypeId = roomTypes["Executive Deluxe"],
                    Name = $"Room {roomNum}",
                    Floor = $"{floor}F",
                    Description = "A step above the standard, with upgraded furnishings, a larger layout, and premium bedding.",
                    PricePerNight = 2500,
                    MaxGuests = 2,
                    Status = RoomStatus.Available,
                    Images = edImages.Select((url, i) => new RoomImage { Url = url, AltText = $"Executive Deluxe Room {roomNum}", SortOrder = i + 1 }).ToList()
                });
            }
        }

        // ── Junior Suite rooms (10 rooms: 601–605, 701–705) ──
        var jsImages = new[]
        {
            "https://images.unsplash.com/photo-1611892440504-42a792e24d32?q=80&w=1200&auto=format&fit=crop",
            "https://images.unsplash.com/photo-1591088398332-8a7791972843?q=80&w=1200&auto=format&fit=crop",
            "https://images.unsplash.com/photo-1578683010236-d716f9a3f461?q=80&w=1200&auto=format&fit=crop",
        };
        for (var floor = 6; floor <= 7; floor++)
        {
            for (var num = 1; num <= 5; num++)
            {
                var roomNum = floor * 100 + num;
                rooms.Add(new Room
                {
                    HotelId = hotel.Id,
                    RoomTypeId = roomTypes["Junior Suite"],
                    Name = $"Room {roomNum}",
                    Floor = $"{floor}F",
                    Description = "Generously proportioned suite with separate living area and premium amenities.",
                    PricePerNight = 2950,
                    MaxGuests = 3,
                    Status = RoomStatus.Available,
                    Images = jsImages.Select((url, i) => new RoomImage { Url = url, AltText = $"Junior Suite Room {roomNum}", SortOrder = i + 1 }).ToList()
                });
            }
        }

        // ── Supreme Suite rooms (5 rooms: 801–805) ──
        var ssImages = new[]
        {
            "https://images.unsplash.com/photo-1596394516093-501ba68a0ba6?q=80&w=1200&auto=format&fit=crop",
            "https://images.unsplash.com/photo-1587985064135-0366536eab42?q=80&w=1200&auto=format&fit=crop",
            "https://images.unsplash.com/photo-1600566752355-35792bedcfea?q=80&w=1200&auto=format&fit=crop",
        };
        for (var num = 1; num <= 5; num++)
        {
            var roomNum = 800 + num;
            rooms.Add(new Room
            {
                HotelId = hotel.Id,
                RoomTypeId = roomTypes["Supreme Suite"],
                Name = $"Room {roomNum}",
                Floor = "8F",
                Description = "Our finest accommodation — king-size bed, private balcony with city view, and luxury bath amenities.",
                PricePerNight = 3800,
                MaxGuests = 4,
                Status = RoomStatus.Available,
                Images = ssImages.Select((url, i) => new RoomImage { Url = url, AltText = $"Supreme Suite Room {roomNum}", SortOrder = i + 1 }).ToList()
            });
        }

        await context.Rooms.AddRangeAsync(rooms);
    }
}
