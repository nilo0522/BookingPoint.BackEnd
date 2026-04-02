namespace HotelBooking.API.Models.DTO.Calendar;

public sealed class CalendarEventDTO
{
    public int Id { get; set; }
    /// <summary>"booking" or "maintenance"</summary>
    public string Type { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public DateTimeOffset Start { get; set; }
    public DateTimeOffset End { get; set; }
    /// <summary>Booking: Pending/Confirmed/CheckedIn/CheckedOut/Cancelled; Maintenance: Pending/InProgress/Completed</summary>
    public string Status { get; set; } = string.Empty;
    public string? GuestName { get; set; }
    public int? GuestCount { get; set; }
    public string? Priority { get; set; } // maintenance only
}

public sealed class CalendarRoomDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Floor { get; set; }
    public string RoomTypeName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public List<CalendarEventDTO> Events { get; set; } = [];
}
