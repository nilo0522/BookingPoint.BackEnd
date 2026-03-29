using System.Net;
using HotelBooking.API.Common.Pagination;
using HotelBooking.API.Common.Responses;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Models.DTO.AdminUsers;
using HotelBooking.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Queries.AdminUsers;

public record GetAllStaffUsersQuery(
    PaginationParams Pagination,
    string? Search,
    string? Role,
    string? Status)
    : IRequest<CommandResult<PagedResult<StaffUserDTO>>>;

public class GetAllStaffUsersQueryHandler
    : IRequestHandler<GetAllStaffUsersQuery, CommandResult<PagedResult<StaffUserDTO>>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;

    public GetAllStaffUsersQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CommandResult<PagedResult<StaffUserDTO>>> Handle(
        GetAllStaffUsersQuery request,
        CancellationToken cancellationToken)
    {
        var customerRoleName = UserRole.Customer.ToString();

        // Get role IDs that are NOT "Customer"
        var staffRoleIds = await _context.Roles
            .AsNoTracking()
            .Where(r => r.Name != customerRoleName)
            .Select(r => r.Id)
            .ToListAsync(cancellationToken);

        // Get user IDs that belong to staff roles
        var staffUserIds = await _context.UserRoles
            .AsNoTracking()
            .Where(ur => staffRoleIds.Contains(ur.RoleId))
            .Select(ur => ur.UserId)
            .Distinct()
            .ToListAsync(cancellationToken);

        // Build a role lookup: userId → roleName
        var userRoleLookup = await _context.UserRoles
            .AsNoTracking()
            .Where(ur => staffRoleIds.Contains(ur.RoleId))
            .Join(_context.Roles,
                ur => ur.RoleId,
                r => r.Id,
                (ur, r) => new { ur.UserId, RoleName = r.Name! })
            .ToDictionaryAsync(
                x => x.UserId,
                x => x.RoleName,
                cancellationToken);

        var query = _context.Users
            .AsNoTracking()
            .Where(u => staffUserIds.Contains(u.Id));

        // Filter by search
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            query = query.Where(u =>
                u.FirstName.ToLower().Contains(search) ||
                u.LastName.ToLower().Contains(search) ||
                (u.Email != null && u.Email.ToLower().Contains(search)));
        }

        // Filter by employment status
        if (!string.IsNullOrWhiteSpace(request.Status)
            && Enum.TryParse<StaffEmploymentStatus>(request.Status, true, out var statusFilter))
        {
            query = query.Where(u => u.EmploymentStatus == statusFilter);
        }

        // Materialize to apply role filter in memory
        var users = await query
            .OrderByDescending(u => u.CreatedAt)
            .Select(u => new
            {
                u.Id,
                u.FirstName,
                u.LastName,
                Email = u.Email ?? string.Empty,
                u.MobileNumber,
                u.EmploymentStatus,
                u.IsActive,
                u.CreatedAt
            })
            .ToListAsync(cancellationToken);

        // Map to DTOs with role
        var dtos = users
            .Select(u => new StaffUserDTO
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Email = u.Email,
                MobileNumber = u.MobileNumber,
                Role = userRoleLookup.GetValueOrDefault(u.Id, string.Empty),
                EmploymentStatus = u.EmploymentStatus?.ToString(),
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt
            })
            .AsQueryable();

        // Filter by role (in memory since role comes from lookup)
        if (!string.IsNullOrWhiteSpace(request.Role)
            && Enum.TryParse<UserRole>(request.Role, true, out var roleFilter)
            && roleFilter != UserRole.Customer)
        {
            var roleStr = roleFilter.ToString();
            dtos = dtos.Where(d => d.Role == roleStr);
        }

        var sorted = dtos.ToList();
        var pagination = request.Pagination;
        var totalCount = sorted.Count;
        var items = sorted
            .Skip((pagination.Page - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToList();

        var pagedResult = new PagedResult<StaffUserDTO>
        {
            Items = items,
            TotalCount = totalCount,
            Page = pagination.Page,
            PageSize = pagination.PageSize
        };

        return new CommandResult<PagedResult<StaffUserDTO>>
        {
            StatusCode = HttpStatusCode.OK,
            Response = pagedResult
        };
    }
}
