namespace HotelBooking.API.Models.DTO.Audit;

public sealed class AuditLogDTO
{
    public int Id { get; set; }
    public string? UserId { get; set; }
    public string? UserEmail { get; set; }
    public string? UserRole { get; set; }
    public string Action { get; set; } = string.Empty;
    public string EntityType { get; set; } = string.Empty;
    public int EntityId { get; set; }
    public string? Metadata { get; set; }
    public DateTimeOffset Timestamp { get; set; }
}
