namespace HotelBooking.API.Models.DTO.Amenities;

public sealed class CreateAmenityDTO
{
    public string Name { get; set; } = string.Empty;
    public string? Icon { get; set; }
}

public sealed class UpdateAmenityDTO
{
    public string Name { get; set; } = string.Empty;
    public string? Icon { get; set; }
}

public sealed class AmenityDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Icon { get; set; }
}
