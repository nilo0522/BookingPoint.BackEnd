using System.Net;
using FluentAssertions;
using HotelBooking.API.Application.Queries.Bookings;
using HotelBooking.API.Common.Abstractions;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Services.AuthServices;
using HotelBooking.Tests.Helpers;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace HotelBooking.Tests.Bookings;

public class GetMyBookingsQueryHandlerTests
{
    private const string UserId = "user-1";

    [Fact]
    public async Task Handle_NotAuthenticated_ReturnsUnauthorized()
    {
        await using var context = TestDbContextFactory.Create(userId: null);

        var currentUser = new Mock<ICurrentUserService>();
        currentUser.Setup(c => c.UserId).Returns((string?)null);

        var handler = new GetMyBookingsQueryHandler(context, currentUser.Object);
        var result = await handler.Handle(new GetMyBookingsQuery(), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Handle_ReturnsOnlyCurrentUserBookings()
    {
        await using var context = TestDbContextFactory.Create(UserId);

        var roomType = new RoomType { Id = 1, Name = "De Luxe" };
        context.RoomTypes.Add(roomType);

        var room = new Room
        {
            Id = 1, Name = "Room A", PricePerNight = 2000, MaxGuests = 2,
            Status = RoomStatus.Available, RoomTypeId = 1, HotelId = 1,
            Images = new List<RoomImage>
            {
                new() { Id = 1, Url = "https://img.test/a.jpg", SortOrder = 1, RoomId = 1 }
            }
        };
        context.Rooms.Add(room);

        context.Bookings.AddRange(
            new Booking
            {
                Id = 1, RoomId = 1, RoomTypeId = 1, UserId = UserId,
                CheckIn = DateTimeOffset.UtcNow.AddDays(1),
                CheckOut = DateTimeOffset.UtcNow.AddDays(3),
                GuestCount = 2, TotalPrice = 4000, Status = BookingStatus.Confirmed
            },
            new Booking
            {
                Id = 2, RoomId = 1, RoomTypeId = 1, UserId = "other-user",
                CheckIn = DateTimeOffset.UtcNow.AddDays(5),
                CheckOut = DateTimeOffset.UtcNow.AddDays(7),
                GuestCount = 1, TotalPrice = 2000, Status = BookingStatus.Pending
            },
            new Booking
            {
                Id = 3, RoomId = 1, RoomTypeId = 1, UserId = UserId,
                CheckIn = DateTimeOffset.UtcNow.AddDays(10),
                CheckOut = DateTimeOffset.UtcNow.AddDays(12),
                GuestCount = 1, TotalPrice = 2000, Status = BookingStatus.Pending
            });

        await context.SaveChangesAsync();

        var currentUser = new Mock<ICurrentUserService>();
        currentUser.Setup(c => c.UserId).Returns(UserId);

        var handler = new GetMyBookingsQueryHandler(context, currentUser.Object);
        var result = await handler.Handle(new GetMyBookingsQuery(), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.StatusCode.Should().Be(HttpStatusCode.OK);
        result.Response.Should().HaveCount(2);
        result.Response!.All(b => b.RoomId == 1).Should().BeTrue();
    }

    [Fact]
    public async Task Handle_OrdersByCreatedAtDescending()
    {
        // Use a controllable date-time mock so we can simulate different CreatedAt values
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var dateTimeMock = new Mock<IDateTimeProvider>();
        var currentUserMock = new Mock<ICurrentUserService>();
        currentUserMock.Setup(c => c.UserId).Returns(UserId);
        currentUserMock.Setup(c => c.IsAuthenticated).Returns(true);

        // First save – older booking
        dateTimeMock.Setup(d => d.UtcNow).Returns(DateTimeOffset.UtcNow.AddHours(-5));
        await using var context = new AppDbContext(options, dateTimeMock.Object, currentUserMock.Object);

        var roomType = new RoomType { Id = 1, Name = "Suite" };
        context.RoomTypes.Add(roomType);

        var room = new Room
        {
            Id = 1, Name = "Room A", PricePerNight = 3000, MaxGuests = 4,
            Status = RoomStatus.Available, RoomTypeId = 1, HotelId = 1,
            Images = new List<RoomImage>()
        };
        context.Rooms.Add(room);

        context.Bookings.Add(new Booking
        {
            Id = 1, RoomId = 1, RoomTypeId = 1, UserId = UserId,
            CheckIn = DateTimeOffset.UtcNow.AddDays(1),
            CheckOut = DateTimeOffset.UtcNow.AddDays(2),
            GuestCount = 1, TotalPrice = 3000, Status = BookingStatus.Pending
        });
        await context.SaveChangesAsync();

        // Second save – newer booking
        dateTimeMock.Setup(d => d.UtcNow).Returns(DateTimeOffset.UtcNow.AddHours(-1));
        context.Bookings.Add(new Booking
        {
            Id = 2, RoomId = 1, RoomTypeId = 1, UserId = UserId,
            CheckIn = DateTimeOffset.UtcNow.AddDays(5),
            CheckOut = DateTimeOffset.UtcNow.AddDays(6),
            GuestCount = 1, TotalPrice = 3000, Status = BookingStatus.Pending
        });
        await context.SaveChangesAsync();

        var handler = new GetMyBookingsQueryHandler(context, currentUserMock.Object);
        var result = await handler.Handle(new GetMyBookingsQuery(), CancellationToken.None);

        result.Response.Should().HaveCount(2);
        result.Response![0].Id.Should().Be(2, "newer booking should come first");
        result.Response[1].Id.Should().Be(1);
    }

    [Fact]
    public async Task Handle_NoBookings_ReturnsEmptyList()
    {
        await using var context = TestDbContextFactory.Create(UserId);

        var currentUser = new Mock<ICurrentUserService>();
        currentUser.Setup(c => c.UserId).Returns(UserId);

        var handler = new GetMyBookingsQueryHandler(context, currentUser.Object);
        var result = await handler.Handle(new GetMyBookingsQuery(), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.StatusCode.Should().Be(HttpStatusCode.OK);
        result.Response.Should().BeEmpty();
    }
}
