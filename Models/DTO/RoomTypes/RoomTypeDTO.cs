namespace HotelBooking.API.Models.DTO.RoomTypes;

public sealed class CreateRoomTypeDTO
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public sealed class UpdateRoomTypeDTO
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}
