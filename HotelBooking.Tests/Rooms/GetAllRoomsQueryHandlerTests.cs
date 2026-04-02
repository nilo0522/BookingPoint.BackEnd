using System.Net;
using FluentAssertions;
using HotelBooking.API.Application.Queries.Rooms;
using HotelBooking.API.Common.Pagination;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Domain.Enums;
using HotelBooking.Tests.Helpers;

namespace HotelBooking.Tests.Rooms;

public class GetAllRoomsQueryHandlerTests
{
    private static GetAllRoomsQuery DefaultQuery() =>
        new(new PaginationParams(), null, null, null, null, null, null, null);
    [Fact]
    public async Task Handle_ReturnsOnlyAvailableRooms()
    {
        await using var context = TestDbContextFactory.Create();

        var roomType = new RoomType { Id = 1, Name = "De Luxe" };
        context.RoomTypes.Add(roomType);

        context.Rooms.AddRange(
            new Room
            {
                Id = 1, Name = "Room A", PricePerNight = 2100, MaxGuests = 2,
                Status = RoomStatus.Available, RoomTypeId = 1, RoomType = roomType, HotelId = 1,
                Images = new List<RoomImage>
                {
                    new() { Id = 1, Url = "https://img.test/a.jpg", SortOrder = 1 }
                }
            },
            new Room
            {
                Id = 2, Name = "Room B", PricePerNight = 3000, MaxGuests = 3,
                Status = RoomStatus.Maintenance, RoomTypeId = 1, RoomType = roomType, HotelId = 1,
                Images = new List<RoomImage>()
            },
            new Room
            {
                Id = 3, Name = "Room C", PricePerNight = 2500, MaxGuests = 2,
                Status = RoomStatus.Available, RoomTypeId = 1, RoomType = roomType, HotelId = 1,
                Images = new List<RoomImage>()
            });

        await context.SaveChangesAsync();

        var handler = new GetAllRoomsQueryHandler(context);
        var result = await handler.Handle(DefaultQuery(), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.StatusCode.Should().Be(HttpStatusCode.OK);
        result.Response!.Items.Should().HaveCount(2);
        result.Response!.Items.Should().OnlyContain(r => r.Status == "Available");
    }

    [Fact]
    public async Task Handle_OrdersByPriceAscending()
    {
        await using var context = TestDbContextFactory.Create();

        var roomType = new RoomType { Id = 1, Name = "Suite" };
        context.RoomTypes.Add(roomType);

        context.Rooms.AddRange(
            new Room
            {
                Id = 1, Name = "Expensive", PricePerNight = 5000, MaxGuests = 4,
                Status = RoomStatus.Available, RoomTypeId = 1, RoomType = roomType, HotelId = 1,
                Images = new List<RoomImage>()
            },
            new Room
            {
                Id = 2, Name = "Cheap", PricePerNight = 1000, MaxGuests = 2,
                Status = RoomStatus.Available, RoomTypeId = 1, RoomType = roomType, HotelId = 1,
                Images = new List<RoomImage>()
            });

        await context.SaveChangesAsync();

        var handler = new GetAllRoomsQueryHandler(context);
        var result = await handler.Handle(DefaultQuery(), CancellationToken.None);

        result.Response!.Items[0].Name.Should().Be("Cheap");
        result.Response.Items[1].Name.Should().Be("Expensive");
    }

    [Fact]
    public async Task Handle_IncludesFirstImageUrl()
    {
        await using var context = TestDbContextFactory.Create();

        var roomType = new RoomType { Id = 1, Name = "De Luxe" };
        context.RoomTypes.Add(roomType);

        context.Rooms.Add(new Room
        {
            Id = 1, Name = "Room A", PricePerNight = 2100, MaxGuests = 2,
            Status = RoomStatus.Available, RoomTypeId = 1, RoomType = roomType, HotelId = 1,
            Images = new List<RoomImage>
            {
                new() { Id = 2, Url = "https://img.test/second.jpg", SortOrder = 2 },
                new() { Id = 1, Url = "https://img.test/first.jpg", SortOrder = 1 }
            }
        });

        await context.SaveChangesAsync();

        var handler = new GetAllRoomsQueryHandler(context);
        var result = await handler.Handle(DefaultQuery(), CancellationToken.None);

        result.Response!.Items[0].ImageUrl.Should().Be("https://img.test/first.jpg");
    }

    [Fact]
    public async Task Handle_ExcludesSoftDeletedRooms()
    {
        await using var context = TestDbContextFactory.Create();

        var roomType = new RoomType { Id = 1, Name = "De Luxe" };
        context.RoomTypes.Add(roomType);

        context.Rooms.Add(new Room
        {
            Id = 1, Name = "Deleted Room", PricePerNight = 2100, MaxGuests = 2,
            Status = RoomStatus.Available, RoomTypeId = 1, RoomType = roomType, HotelId = 1,
            IsDeleted = true,
            Images = new List<RoomImage>()
        });

        await context.SaveChangesAsync();

        var handler = new GetAllRoomsQueryHandler(context);
        var result = await handler.Handle(DefaultQuery(), CancellationToken.None);

        result.Response!.Items.Should().BeEmpty();
    }
}
