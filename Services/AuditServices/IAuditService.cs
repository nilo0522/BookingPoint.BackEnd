using HotelBooking.API.Domain.Enums;

namespace HotelBooking.API.Services.AuditServices;

public interface IAuditService : IService
{
    Task LogAsync(
        AuditActionType action,
        string entityType,
        int entityId,
        string? metadata = null);
}
