namespace HotelBooking.API.Models.DTO.Guests;

public sealed class GuestListDTO
{
    public string Id { get; set; } = string.Empty; // user ID or email-based synthetic ID
    public string? UserId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public bool IsRegistered { get; set; }
    public bool IsActive { get; set; }
    public int TotalBookings { get; set; }
    public DateTimeOffset? LastStayDate { get; set; }
    public DateTimeOffset? MemberSince { get; set; }
}

public sealed class GuestDetailDTO
{
    public string? UserId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public bool IsRegistered { get; set; }
    public bool IsActive { get; set; }
    public DateTimeOffset? MemberSince { get; set; }
    public int TotalBookings { get; set; }
    public decimal TotalSpent { get; set; }
    public List<GuestBookingSummaryDTO> Bookings { get; set; } = [];
}

public sealed class GuestBookingSummaryDTO
{
    public int Id { get; set; }
    public string RoomName { get; set; } = string.Empty;
    public DateTimeOffset CheckInDate { get; set; }
    public DateTimeOffset CheckOutDate { get; set; }
    public decimal TotalPrice { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
}
