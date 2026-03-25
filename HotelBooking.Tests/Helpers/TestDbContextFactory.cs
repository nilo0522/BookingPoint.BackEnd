using HotelBooking.API.Common.Abstractions;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Services.AuthServices;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace HotelBooking.Tests.Helpers;

public static class TestDbContextFactory
{
    public static AppDbContext Create(string? userId = null)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var dateTimeMock = new Mock<IDateTimeProvider>();
        dateTimeMock
            .Setup(d => d.UtcNow)
            .Returns(DateTimeOffset.UtcNow);

        var currentUserMock = new Mock<ICurrentUserService>();
        currentUserMock.Setup(c => c.UserId).Returns(userId);
        currentUserMock.Setup(c => c.IsAuthenticated).Returns(userId != null);

        return new AppDbContext(options, dateTimeMock.Object, currentUserMock.Object);
    }
}
