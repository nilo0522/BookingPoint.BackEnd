using HotelBooking.API.Models.DTO.Amenities;
using HotelBooking.API.Models.DTO.Rooms;

namespace HotelBooking.API.Models.DTO.Availability;

public record AvailabilityResultDTO(
    bool IsAvailable,
    string? Reason
);

public record RoomTypeAvailabilityDTO(
    int RoomTypeId,
    string RoomTypeName,
    int TotalRooms,
    int AvailableRooms
);

public record UnavailableDateDTO(
    DateTimeOffset Start,
    DateTimeOffset End,
    string Reason
);

/// <summary>
/// Enriched room type with availability, aggregated from rooms of that type.
/// Used by the public rooms page to display room types with availability counts.
/// </summary>
public sealed class RoomTypeWithAvailabilityDTO
{
    public int RoomTypeId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal PricePerNight { get; set; }
    public int MaxGuests { get; set; }
    public string? BedSize { get; set; }
    public string? RoomSize { get; set; }
    public string? ImageUrl { get; set; }
    public List<RoomImageDTO> Images { get; set; } = [];
    public List<AmenityDTO> Amenities { get; set; } = [];
    public int TotalRooms { get; set; }
    public int AvailableRooms { get; set; }
}
