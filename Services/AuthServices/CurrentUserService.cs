using System.Security.Claims;

namespace HotelBooking.API.Services.AuthServices;

public sealed class CurrentUserService : ICurrentUserService, IService
{
    private readonly IHttpContextAccessor _accessor;

    public CurrentUserService(IHttpContextAccessor accessor)
    {
        _accessor = accessor;
    }

    private ClaimsPrincipal? User =>
        _accessor.HttpContext?.User;

    public string? UserId =>
        User?.FindFirstValue(ClaimTypes.NameIdentifier);

    public string? Email =>
        User?.FindFirstValue(ClaimTypes.Email);

    public string? Role =>
        User?.FindFirstValue(ClaimTypes.Role);

    public bool IsAuthenticated =>
        User?.Identity?.IsAuthenticated ?? false;
}
