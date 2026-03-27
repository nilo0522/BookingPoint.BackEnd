using HotelBooking.API.Common.Abstractions;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Services.AuthServices;

namespace HotelBooking.API.Services.AuditServices;

public sealed class AuditService : IAuditService
{
    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _dateTime;
    private readonly ILogger<AuditService> _logger;

    public AuditService(
        AppDbContext context,
        ICurrentUserService currentUser,
        IDateTimeProvider dateTime,
        ILogger<AuditService> logger)
    {
        _context = context;
        _currentUser = currentUser;
        _dateTime = dateTime;
        _logger = logger;
    }

    public async Task LogAsync(
        AuditActionType action,
        string entityType,
        int entityId,
        string? metadata = null)
    {
        try
        {
            var log = new AuditLog
            {
                UserId = _currentUser.UserId,
                UserRole = _currentUser.Role,
                Action = action,
                EntityType = entityType,
                EntityId = entityId,
                Metadata = metadata,
                Timestamp = _dateTime.UtcNow
            };

            await _context.AuditLogs.AddAsync(log);
            await _context.SaveChangesAsync();

            _logger.LogDebug(
                "Audit: {Action} on {EntityType}#{EntityId} by {UserId}",
                action,
                entityType,
                entityId,
                _currentUser.UserId ?? "system");
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to write audit log: {Action} on {EntityType}#{EntityId}",
                action,
                entityType,
                entityId);
        }
    }
}
