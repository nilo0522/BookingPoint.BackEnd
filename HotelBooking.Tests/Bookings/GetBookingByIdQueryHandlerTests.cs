using System.Net;
using FluentAssertions;
using HotelBooking.API.Application.Queries.Bookings;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Services.AuthServices;
using HotelBooking.Tests.Helpers;
using Moq;

namespace HotelBooking.Tests.Bookings;

public class GetBookingByIdQueryHandlerTests
{
    private const string UserId = "user-1";

    [Fact]
    public async Task Handle_NotAuthenticated_ReturnsUnauthorized()
    {
        await using var context = TestDbContextFactory.Create(userId: null);

        var currentUser = new Mock<ICurrentUserService>();
        currentUser.Setup(c => c.UserId).Returns((string?)null);

        var handler = new GetBookingByIdQueryHandler(context, currentUser.Object);
        var result = await handler.Handle(new GetBookingByIdQuery(1), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Handle_BookingNotFound_ReturnsNotFound()
    {
        await using var context = TestDbContextFactory.Create(UserId);

        var currentUser = new Mock<ICurrentUserService>();
        currentUser.Setup(c => c.UserId).Returns(UserId);

        var handler = new GetBookingByIdQueryHandler(context, currentUser.Object);
        var result = await handler.Handle(new GetBookingByIdQuery(999), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Handle_BookingBelongsToOtherUser_ReturnsNotFound()
    {
        await using var context = TestDbContextFactory.Create(UserId);

        var roomType = new RoomType { Id = 1, Name = "Standard" };
        context.RoomTypes.Add(roomType);

        var room = new Room
        {
            Id = 1, Name = "Room A", PricePerNight = 2000, MaxGuests = 2,
            Status = RoomStatus.Available, RoomTypeId = 1, HotelId = 1,
            RoomType = roomType,
            Images = new List<RoomImage>()
        };
        context.Rooms.Add(room);

        context.Bookings.Add(new Booking
        {
            Id = 1, RoomId = 1, RoomTypeId = 1, UserId = "other-user",
            CheckIn = DateTimeOffset.UtcNow.AddDays(1),
            CheckOut = DateTimeOffset.UtcNow.AddDays(3),
            GuestCount = 1, TotalPrice = 4000, Status = BookingStatus.Confirmed
        });
        await context.SaveChangesAsync();

        var currentUser = new Mock<ICurrentUserService>();
        currentUser.Setup(c => c.UserId).Returns(UserId);

        var handler = new GetBookingByIdQueryHandler(context, currentUser.Object);
        var result = await handler.Handle(new GetBookingByIdQuery(1), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Handle_ValidBooking_ReturnsDetailWithNightsCalculation()
    {
        await using var context = TestDbContextFactory.Create(UserId);

        var roomType = new RoomType { Id = 1, Name = "De Luxe" };
        context.RoomTypes.Add(roomType);

        var room = new Room
        {
            Id = 1, Name = "Ocean View", PricePerNight = 3500, MaxGuests = 4,
            Status = RoomStatus.Available, RoomTypeId = 1, HotelId = 1,
            RoomType = roomType,
            Images = new List<RoomImage>
            {
                new() { Id = 1, Url = "https://img.test/a.jpg", SortOrder = 2, RoomId = 1 },
                new() { Id = 2, Url = "https://img.test/b.jpg", SortOrder = 1, RoomId = 1 }
            }
        };
        context.Rooms.Add(room);

        var checkIn = DateTimeOffset.UtcNow.AddDays(1);
        var checkOut = DateTimeOffset.UtcNow.AddDays(4);
        var expectedNights = (checkOut.Date - checkIn.Date).Days;

        context.Bookings.Add(new Booking
        {
            Id = 1, RoomId = 1, RoomTypeId = 1, UserId = UserId,
            CheckIn = checkIn, CheckOut = checkOut,
            GuestCount = 2, TotalPrice = expectedNights * 3500m,
            Status = BookingStatus.Confirmed,
            SpecialRequests = "Extra pillows"
        });
        await context.SaveChangesAsync();

        var currentUser = new Mock<ICurrentUserService>();
        currentUser.Setup(c => c.UserId).Returns(UserId);

        var handler = new GetBookingByIdQueryHandler(context, currentUser.Object);
        var result = await handler.Handle(new GetBookingByIdQuery(1), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.StatusCode.Should().Be(HttpStatusCode.OK);

        var detail = result.Response!;
        detail.Id.Should().Be(1);
        detail.RoomName.Should().Be("Ocean View");
        detail.RoomTypeName.Should().Be("De Luxe");
        detail.PricePerNight.Should().Be(3500);
        detail.Nights.Should().Be(expectedNights);
        detail.GuestCount.Should().Be(2);
        detail.TotalPrice.Should().Be(expectedNights * 3500m);
        detail.Status.Should().Be("Confirmed");
        detail.SpecialRequests.Should().Be("Extra pillows");

        // Images should be sorted by SortOrder
        detail.RoomImages.Should().HaveCount(2);
        detail.RoomImages[0].Should().Be("https://img.test/b.jpg");
        detail.RoomImages[1].Should().Be("https://img.test/a.jpg");
    }
}
