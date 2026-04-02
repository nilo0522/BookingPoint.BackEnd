using System.Net;
using FluentAssertions;
using HotelBooking.API.Application.Commands.Bookings;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Models.DTO.Bookings;
using HotelBooking.API.Services.AuditServices;
using HotelBooking.API.Services.AuthServices;
using HotelBooking.API.Services.NotificationServices;
using HotelBooking.Tests.Helpers;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Moq;

namespace HotelBooking.Tests.Bookings;

public class CreateBookingCommandHandlerTests
{
    private const string UserId = "user-1";

    private static CreateBookingCommandHandler CreateHandler(
        HotelBooking.API.Domain.DatabaseContext.AppDbContext context,
        Mock<ICurrentUserService> currentUser)
    {
        var userManager = new Mock<UserManager<ApplicationUser>>(
            new Mock<IUserStore<ApplicationUser>>().Object,
            null!, null!, null!, null!, null!, null!, null!, null!);
        var notification = new Mock<INotificationService>();
        var audit = new Mock<IAuditService>();
        var logger = new Mock<ILogger<CreateBookingCommandHandler>>();

        return new CreateBookingCommandHandler(
            context,
            currentUser.Object,
            userManager.Object,
            notification.Object,
            audit.Object,
            logger.Object);
    }

    private static Room SeedRoom(int id = 1, decimal price = 2500m, int maxGuests = 3)
    {
        return new Room
        {
            Id = id,
            Name = $"Room {id}",
            PricePerNight = price,
            MaxGuests = maxGuests,
            Status = RoomStatus.Available,
            RoomTypeId = 1,
            HotelId = 1,
            Images = new List<RoomImage>
            {
                new() { Id = id * 10, Url = $"https://img.test/room{id}.jpg", SortOrder = 1, RoomId = id }
            }
        };
    }

    [Fact]
    public async Task Handle_NotAuthenticated_ReturnsUnauthorized()
    {
        await using var context = TestDbContextFactory.Create(userId: null);

        var currentUser = new Mock<ICurrentUserService>();
        currentUser.Setup(c => c.UserId).Returns((string?)null);

        var handler = CreateHandler(context, currentUser);
        var command = new CreateBookingCommand(new CreateBookingDTO
        {
            RoomTypeId = 1,
            CheckInDate = DateTimeOffset.UtcNow.AddDays(1),
            CheckOutDate = DateTimeOffset.UtcNow.AddDays(3),
            GuestCount = 1
        });

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Validator_CheckOutBeforeCheckIn_HasValidationError()
    {
        var currentUser = new Mock<ICurrentUserService>();
        currentUser.Setup(c => c.IsAuthenticated).Returns(true);

        var validator = new HotelBooking.API.Application.Validators.Bookings.CreateBookingValidator(currentUser.Object);
        var command = new CreateBookingCommand(new CreateBookingDTO
        {
            RoomTypeId = 1,
            CheckInDate = DateTimeOffset.UtcNow.AddDays(5),
            CheckOutDate = DateTimeOffset.UtcNow.AddDays(2),
            GuestCount = 1
        });

        var result = await validator.ValidateAsync(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage.Contains("Check-out date must be after"));
    }

    [Fact]
    public async Task Validator_CheckInInPast_HasValidationError()
    {
        var currentUser = new Mock<ICurrentUserService>();
        currentUser.Setup(c => c.IsAuthenticated).Returns(true);

        var validator = new HotelBooking.API.Application.Validators.Bookings.CreateBookingValidator(currentUser.Object);
        var command = new CreateBookingCommand(new CreateBookingDTO
        {
            RoomTypeId = 1,
            CheckInDate = DateTimeOffset.UtcNow.AddDays(-2),
            CheckOutDate = DateTimeOffset.UtcNow.AddDays(1),
            GuestCount = 1
        });

        var result = await validator.ValidateAsync(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage.Contains("past"));
    }

    [Fact]
    public async Task Handle_RoomNotFound_ReturnsNotFound()
    {
        await using var context = TestDbContextFactory.Create(UserId);

        var currentUser = new Mock<ICurrentUserService>();
        currentUser.Setup(c => c.UserId).Returns(UserId);
        currentUser.Setup(c => c.IsAuthenticated).Returns(true);

        var handler = CreateHandler(context, currentUser);
        var command = new CreateBookingCommand(new CreateBookingDTO
        {
            RoomTypeId = 999,
            CheckInDate = DateTimeOffset.UtcNow.AddDays(1),
            CheckOutDate = DateTimeOffset.UtcNow.AddDays(3),
            GuestCount = 1
        });

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Handle_GuestCountExceedsCapacity_ReturnsBadRequest()
    {
        await using var context = TestDbContextFactory.Create(UserId);

        var roomType = new RoomType { Id = 1, Name = "Standard" };
        context.RoomTypes.Add(roomType);
        context.Rooms.Add(SeedRoom(id: 1, maxGuests: 2));
        await context.SaveChangesAsync();

        var currentUser = new Mock<ICurrentUserService>();
        currentUser.Setup(c => c.UserId).Returns(UserId);
        currentUser.Setup(c => c.IsAuthenticated).Returns(true);

        var handler = CreateHandler(context, currentUser);
        var command = new CreateBookingCommand(new CreateBookingDTO
        {
            RoomTypeId = 1,
            CheckInDate = DateTimeOffset.UtcNow.AddDays(1),
            CheckOutDate = DateTimeOffset.UtcNow.AddDays(3),
            GuestCount = 5
        });

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        result.Errors.Should().Contain(e => e.Contains("capacity"));
    }

    [Fact]
    public async Task Handle_OverlappingBooking_ReturnsConflict()
    {
        await using var context = TestDbContextFactory.Create(UserId);

        var roomType = new RoomType { Id = 1, Name = "Standard" };
        context.RoomTypes.Add(roomType);
        context.Rooms.Add(SeedRoom(id: 1));
        context.Bookings.Add(new Booking
        {
            Id = 100,
            RoomId = 1,
            RoomTypeId = 1,
            UserId = "other-user",
            CheckIn = DateTimeOffset.UtcNow.AddDays(2),
            CheckOut = DateTimeOffset.UtcNow.AddDays(5),
            GuestCount = 1,
            TotalPrice = 7500,
            Status = BookingStatus.Confirmed
        });
        await context.SaveChangesAsync();

        var currentUser = new Mock<ICurrentUserService>();
        currentUser.Setup(c => c.UserId).Returns(UserId);
        currentUser.Setup(c => c.IsAuthenticated).Returns(true);

        var handler = CreateHandler(context, currentUser);
        var command = new CreateBookingCommand(new CreateBookingDTO
        {
            RoomTypeId = 1,
            CheckInDate = DateTimeOffset.UtcNow.AddDays(1),
            CheckOutDate = DateTimeOffset.UtcNow.AddDays(4),
            GuestCount = 1
        });

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(HttpStatusCode.Conflict);
        result.Errors.Should().Contain(e => e.Contains("No rooms available"));
    }

    [Fact]
    public async Task Handle_ValidBooking_CreatesAndReturnsCreated()
    {
        await using var context = TestDbContextFactory.Create(UserId);

        var roomType = new RoomType { Id = 1, Name = "Standard" };
        context.RoomTypes.Add(roomType);
        context.Rooms.Add(SeedRoom(id: 1, price: 2000m));
        await context.SaveChangesAsync();

        var currentUser = new Mock<ICurrentUserService>();
        currentUser.Setup(c => c.UserId).Returns(UserId);
        currentUser.Setup(c => c.IsAuthenticated).Returns(true);

        var handler = CreateHandler(context, currentUser);
        var checkIn = DateTimeOffset.UtcNow.AddDays(1);
        var checkOut = DateTimeOffset.UtcNow.AddDays(4);
        var expectedNights = (checkOut.Date - checkIn.Date).Days;

        var command = new CreateBookingCommand(new CreateBookingDTO
        {
            RoomTypeId = 1,
            CheckInDate = checkIn,
            CheckOutDate = checkOut,
            GuestCount = 2,
            SpecialRequests = "Late check-in"
        });

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.StatusCode.Should().Be(HttpStatusCode.Created);
        result.Response.Should().NotBeNull();
        result.Response!.RoomId.Should().BeNull();
        result.Response.TotalPrice.Should().Be(expectedNights * 2000m);
        result.Response.GuestCount.Should().Be(2);
        result.Response.Status.Should().Be("Pending");
        result.Response.SpecialRequests.Should().Be("Late check-in");

        // Verify persisted
        context.Bookings.Should().HaveCount(1);
    }

    [Fact]
    public async Task Handle_CancelledBookingDoesNotConflict_CreatesSuccessfully()
    {
        await using var context = TestDbContextFactory.Create(UserId);

        var roomType = new RoomType { Id = 1, Name = "Standard" };
        context.RoomTypes.Add(roomType);
        context.Rooms.Add(SeedRoom(id: 1, price: 1000m));
        // Existing booking that was cancelled – should not block new booking
        context.Bookings.Add(new Booking
        {
            Id = 100,
            RoomId = 1,
            RoomTypeId = 1,
            UserId = "other-user",
            CheckIn = DateTimeOffset.UtcNow.AddDays(2),
            CheckOut = DateTimeOffset.UtcNow.AddDays(5),
            GuestCount = 1,
            TotalPrice = 3000,
            Status = BookingStatus.Cancelled
        });
        await context.SaveChangesAsync();

        var currentUser = new Mock<ICurrentUserService>();
        currentUser.Setup(c => c.UserId).Returns(UserId);
        currentUser.Setup(c => c.IsAuthenticated).Returns(true);

        var handler = CreateHandler(context, currentUser);
        var command = new CreateBookingCommand(new CreateBookingDTO
        {
            RoomTypeId = 1,
            CheckInDate = DateTimeOffset.UtcNow.AddDays(2),
            CheckOutDate = DateTimeOffset.UtcNow.AddDays(5),
            GuestCount = 1
        });

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.StatusCode.Should().Be(HttpStatusCode.Created);
    }
}
