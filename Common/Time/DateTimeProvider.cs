using HotelBooking.API.Common.Abstractions;

namespace HotelBooking.API.Common.Time;

public sealed class DateTimeProvider : IDateTimeProvider
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
