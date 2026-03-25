namespace HotelBooking.API.Services.AuthServices;

public interface IJwtService
{
    string GenerateToken(string userId, string role);
}
