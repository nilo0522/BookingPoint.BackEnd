namespace HotelBooking.API.Models.Settings;

public sealed class BlobStorageSettings
{
    public string DefaultConnection { get; set; } = string.Empty;
    public string Container { get; set; } = string.Empty;
}
