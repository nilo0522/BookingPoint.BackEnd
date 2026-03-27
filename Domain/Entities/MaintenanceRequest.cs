using HotelBooking.API.Domain.Enums;

namespace HotelBooking.API.Domain.Entities;

public sealed class MaintenanceRequest : BaseEntity
{
    public int RoomId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public MaintenanceStatus Status { get; set; } = MaintenanceStatus.Pending;
    public MaintenancePriority Priority { get; set; } = MaintenancePriority.Medium;
    public bool IsBlockingRoom { get; set; }
    public DateTimeOffset? BlockStart { get; set; }
    public DateTimeOffset? BlockEnd { get; set; }
    public string RequestedBy { get; set; } = string.Empty;
    public string? AssignedTo { get; set; }
    public string? Notes { get; set; }

    // Navigation
    public Room Room { get; set; } = null!;
    public ApplicationUser RequestedByUser { get; set; } = null!;
}
