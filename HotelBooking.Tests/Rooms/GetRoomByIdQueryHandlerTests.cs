using System.Net;
using FluentAssertions;
using HotelBooking.API.Application.Queries.Rooms;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Domain.Enums;
using HotelBooking.Tests.Helpers;

namespace HotelBooking.Tests.Rooms;

public class GetRoomByIdQueryHandlerTests
{
    [Fact]
    public async Task Handle_RoomExists_ReturnsRoomDetail()
    {
        await using var context = TestDbContextFactory.Create();

        var roomType = new RoomType { Id = 1, Name = "Junior Suite", Description = "A suite" };
        context.RoomTypes.Add(roomType);

        context.Rooms.Add(new Room
        {
            Id = 10, Name = "Suite 10", PricePerNight = 2950, MaxGuests = 3,
            Status = RoomStatus.Available, RoomTypeId = 1, RoomType = roomType, HotelId = 1,
            Images = new List<RoomImage>
            {
                new() { Id = 1, Url = "https://img.test/1.jpg", AltText = "Main", SortOrder = 1 },
                new() { Id = 2, Url = "https://img.test/2.jpg", AltText = "Bath", SortOrder = 2 }
            }
        });

        await context.SaveChangesAsync();

        var handler = new GetRoomByIdQueryHandler(context);
        var result = await handler.Handle(new GetRoomByIdQuery(10), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.StatusCode.Should().Be(HttpStatusCode.OK);

        var dto = result.Response!;
        dto.Id.Should().Be(10);
        dto.Name.Should().Be("Suite 10");
        dto.PricePerNight.Should().Be(2950);
        dto.RoomType.Name.Should().Be("Junior Suite");
        dto.Images.Should().HaveCount(2);
        dto.Images[0].Url.Should().Be("https://img.test/1.jpg");
    }

    [Fact]
    public async Task Handle_RoomNotFound_Returns404()
    {
        await using var context = TestDbContextFactory.Create();

        var handler = new GetRoomByIdQueryHandler(context);
        var result = await handler.Handle(new GetRoomByIdQuery(999), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(HttpStatusCode.NotFound);
        result.Errors.Should().Contain("Room not found.");
    }

    [Fact]
    public async Task Handle_SoftDeletedRoom_Returns404()
    {
        await using var context = TestDbContextFactory.Create();

        var roomType = new RoomType { Id = 1, Name = "De Luxe" };
        context.RoomTypes.Add(roomType);

        context.Rooms.Add(new Room
        {
            Id = 5, Name = "Deleted", PricePerNight = 2100, MaxGuests = 2,
            Status = RoomStatus.Available, RoomTypeId = 1, RoomType = roomType, HotelId = 1,
            IsDeleted = true,
            Images = new List<RoomImage>()
        });

        await context.SaveChangesAsync();

        var handler = new GetRoomByIdQueryHandler(context);
        var result = await handler.Handle(new GetRoomByIdQuery(5), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Handle_ImagesOrderedBySortOrder()
    {
        await using var context = TestDbContextFactory.Create();

        var roomType = new RoomType { Id = 1, Name = "Suite" };
        context.RoomTypes.Add(roomType);

        context.Rooms.Add(new Room
        {
            Id = 7, Name = "Room 7", PricePerNight = 3800, MaxGuests = 4,
            Status = RoomStatus.Available, RoomTypeId = 1, RoomType = roomType, HotelId = 1,
            Images = new List<RoomImage>
            {
                new() { Id = 3, Url = "https://img.test/third.jpg", SortOrder = 3 },
                new() { Id = 1, Url = "https://img.test/first.jpg", SortOrder = 1 },
                new() { Id = 2, Url = "https://img.test/second.jpg", SortOrder = 2 }
            }
        });

        await context.SaveChangesAsync();

        var handler = new GetRoomByIdQueryHandler(context);
        var result = await handler.Handle(new GetRoomByIdQuery(7), CancellationToken.None);

        result.Response!.Images[0].Url.Should().Be("https://img.test/first.jpg");
        result.Response.Images[1].Url.Should().Be("https://img.test/second.jpg");
        result.Response.Images[2].Url.Should().Be("https://img.test/third.jpg");
    }
}
