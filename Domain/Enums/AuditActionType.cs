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
    RoomTypeCreated,
    RoomTypeUpdated,
    RoomTypeDeleted,
    AmenityCreated,
    AmenityUpdated,
    AmenityDeleted,
    RefundRequested,
    CompanyFolioCreated,
    CompanyFolioUpdated
}
