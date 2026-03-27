namespace HotelBooking.API.Services.NotificationServices;

public interface INotificationService : IService
{
    Task SendBookingCreatedAsync(BookingNotification notification);
    Task SendPaymentSuccessfulAsync(BookingNotification notification);
    Task SendBookingCancelledAsync(BookingNotification notification);
}

public sealed class BookingNotification
{
    public int BookingId { get; set; }
    public string GuestName { get; set; } = string.Empty;
    public string GuestEmail { get; set; } = string.Empty;
    public string RoomName { get; set; } = string.Empty;
    public DateTimeOffset CheckIn { get; set; }
    public DateTimeOffset CheckOut { get; set; }
    public decimal TotalPrice { get; set; }
    public string? PaymentMethod { get; set; }
}
