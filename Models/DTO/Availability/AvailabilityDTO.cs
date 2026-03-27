namespace HotelBooking.API.Models.DTO.Availability;

public record AvailabilityResultDTO(
    bool IsAvailable,
    string? Reason
);

public record UnavailableDateDTO(
    DateTimeOffset Start,
    DateTimeOffset End,
    string Reason
);
