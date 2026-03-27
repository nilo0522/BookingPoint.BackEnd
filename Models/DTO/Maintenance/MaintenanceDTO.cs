namespace HotelBooking.API.Models.DTO.Maintenance;

public record CreateMaintenanceRequestDTO(
    int RoomId,
    string Title,
    string? Description,
    string Priority,
    bool IsBlockingRoom,
    DateTimeOffset? BlockStart,
    DateTimeOffset? BlockEnd,
    string? AssignedTo,
    string? Notes
);

public record UpdateMaintenanceStatusDTO(
    string Status,
    string? Notes
);

public record MaintenanceRequestDTO
{
    public int Id { get; init; }
    public int RoomId { get; init; }
    public string RoomName { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string Status { get; init; } = string.Empty;
    public string Priority { get; init; } = string.Empty;
    public bool IsBlockingRoom { get; init; }
    public DateTimeOffset? BlockStart { get; init; }
    public DateTimeOffset? BlockEnd { get; init; }
    public string RequestedBy { get; init; } = string.Empty;
    public string? RequestedByName { get; init; }
    public string? AssignedTo { get; init; }
    public string? Notes { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
}
