namespace HotelBooking.API.Domain.Enums;

public enum AuditActionType
{
    BookingCreated,
    OfflineBookingCreated,
    BookingStatusUpdated,
    BookingCancelled,
    MaintenanceRequestCreated,
    MaintenanceStatusUpdated,
    RoomCreated,
    RoomUpdated,
    RoomDeleted,
    RefundRequested
}
