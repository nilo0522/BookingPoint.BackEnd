using HotelBooking.API.Models.DTO.Amenities;

namespace HotelBooking.API.Models.DTO.Rooms;

public sealed class CreateRoomImageDTO
{
    public string Url { get; set; } = string.Empty;
    public string? AltText { get; set; }
    public bool IsPrimary { get; set; }
}

/// <summary>
/// Used for multipart/form-data room creation and image management.
/// Each entry is either a file upload (File != null) or a URL reference (Url != null).
/// </summary>
public sealed class RoomImageInputDTO
{
    /// <summary>Uploaded file. Mutually exclusive with Url.</summary>
    public IFormFile? File { get; set; }

    /// <summary>External or previously-uploaded URL. Mutually exclusive with File.</summary>
    public string? Url { get; set; }

    public string? AltText { get; set; }
    public bool IsPrimary { get; set; }
    public int SortOrder { get; set; }
}

/// <summary>
/// Bound from multipart/form-data for POST /api/rooms/with-images
/// </summary>
public sealed class CreateRoomWithImagesRequest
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

    /// <summary>File uploads (field name: "files").</summary>
    public List<IFormFile>? Files { get; set; }

    /// <summary>
    /// URL-based images as a JSON array string (field name: "imageUrls").
    /// Each item: { "url": "...", "altText": "...", "isPrimary": true }
    /// </summary>
    public string? ImageUrls { get; set; }

    /// <summary>Amenity IDs as a JSON array string (field name: "amenityIds").</summary>
    public string? AmenityIds { get; set; }
}

/// <summary>
/// Bound from multipart/form-data for PUT /api/rooms/{id}/images
/// Replaces ALL images on the room.
/// </summary>
public sealed class SetRoomImagesRequest
{
    /// <summary>File uploads (field name: "files").</summary>
    public List<IFormFile>? Files { get; set; }

    /// <summary>
    /// URL-based images as a JSON array string (field name: "imageUrls").
    /// Each item: { "url": "...", "altText": "...", "isPrimary": true, "sortOrder": 0 }
    /// </summary>
    public string? ImageUrls { get; set; }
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
    public RoomBookingSnapshotDTO? CurrentBooking { get; set; }
    public RoomBookingSnapshotDTO? NextBooking { get; set; }
}

public sealed class RoomBookingSnapshotDTO
{
    public int BookingId { get; set; }
    public string GuestName { get; set; } = string.Empty;
    public DateTimeOffset CheckInDate { get; set; }
    public DateTimeOffset CheckOutDate { get; set; }
    public string Status { get; set; } = string.Empty;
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
