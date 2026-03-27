using HotelBooking.API.Models.DTO.Amenities;

namespace HotelBooking.API.Models.DTO.Rooms;

public sealed class CreateRoomImageDTO
{
    public string Url { get; set; } = string.Empty;
    public string? AltText { get; set; }
    public bool IsPrimary { get; set; }
}

public sealed class CreateRoomDTO
{
    public int HotelId { get; set; }
    public int RoomTypeId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal PricePerNight { get; set; }
    public int MaxGuests { get; set; }
    public string? BedSize { get; set; }
    public string? RoomSize { get; set; }
    public string? Floor { get; set; }
    public string? Inclusions { get; set; }
    public string? ImageUrl { get; set; }
    public List<CreateRoomImageDTO>? Images { get; set; }
    public List<int>? AmenityIds { get; set; }
}

public sealed class UpdateRoomDTO
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal PricePerNight { get; set; }
    public int MaxGuests { get; set; }
    public int RoomTypeId { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? BedSize { get; set; }
    public string? RoomSize { get; set; }
    public string? Floor { get; set; }
    public string? Inclusions { get; set; }
    public string? ImageUrl { get; set; }
    public List<CreateRoomImageDTO>? Images { get; set; }
    public List<int>? AmenityIds { get; set; }
}

public sealed class RoomDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal PricePerNight { get; set; }
    public int MaxGuests { get; set; }
    public string Status { get; set; } = string.Empty;
    public string RoomTypeName { get; set; } = string.Empty;
    public string? BedSize { get; set; }
    public string? RoomSize { get; set; }
    public string? ImageUrl { get; set; }
    public List<AmenityDTO> Amenities { get; set; } = [];
}

public sealed class AdminRoomDTO
{
    public int Id { get; set; }
    public int HotelId { get; set; }
    public int RoomTypeId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal PricePerNight { get; set; }
    public int MaxGuests { get; set; }
    public string Status { get; set; } = string.Empty;
    public string RoomTypeName { get; set; } = string.Empty;
    public string? BedSize { get; set; }
    public string? RoomSize { get; set; }
    public string? Floor { get; set; }
    public string? Inclusions { get; set; }
    public string? ImageUrl { get; set; }
    public List<RoomImageDTO> Images { get; set; } = [];
    public List<AmenityDTO> Amenities { get; set; } = [];
    public DateTimeOffset CreatedAt { get; set; }
}

public sealed class RoomDetailDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal PricePerNight { get; set; }
    public int MaxGuests { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? BedSize { get; set; }
    public string? RoomSize { get; set; }
    public string? Floor { get; set; }
    public string? Inclusions { get; set; }
    public RoomTypeDTO RoomType { get; set; } = null!;
    public List<RoomImageDTO> Images { get; set; } = [];
    public List<AmenityDTO> Amenities { get; set; } = [];
}

public sealed class RoomTypeDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public sealed class RoomImageDTO
{
    public int Id { get; set; }
    public string Url { get; set; } = string.Empty;
    public string? AltText { get; set; }
    public int SortOrder { get; set; }
    public bool IsPrimary { get; set; }
}
