using System.Linq.Expressions;
using System.Reflection;
using HotelBooking.API.Common.Abstractions;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Domain.Interfaces;
using HotelBooking.API.Services.AuthServices;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Domain.DatabaseContext;

public class AppDbContext
    : IdentityDbContext<ApplicationUser, ApplicationRole, string>
{
    private readonly IDateTimeProvider _dateTime;
    private readonly ICurrentUserService _currentUser;

    public AppDbContext(
        DbContextOptions<AppDbContext> options,
        IDateTimeProvider dateTime,
        ICurrentUserService currentUser)
        : base(options)
    {
        _dateTime = dateTime;
        _currentUser = currentUser;
    }

    public DbSet<Hotel> Hotels => Set<Hotel>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<RoomType> RoomTypes => Set<RoomType>();
    public DbSet<Amenity> Amenities => Set<Amenity>();
    public DbSet<RoomAmenity> RoomAmenities => Set<RoomAmenity>();
    public DbSet<RoomImage> RoomImages => Set<RoomImage>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<MaintenanceRequest> MaintenanceRequests => Set<MaintenanceRequest>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<RefundRequest> RefundRequests => Set<RefundRequest>();
    public DbSet<CompanyFolio> CompanyFolios => Set<CompanyFolio>();
    public DbSet<CompanyFolioTransaction> CompanyFolioTransactions => Set<CompanyFolioTransaction>();
    public DbSet<CompanyFolioItem> CompanyFolioItems => Set<CompanyFolioItem>();
    public DbSet<WebsiteSetting> WebsiteSettings => Set<WebsiteSetting>();
    public DbSet<HeroSlide> HeroSlides => Set<HeroSlide>();
    public DbSet<Promotion> Promotions => Set<Promotion>();
    public DbSet<ServiceItem> ServiceItems => Set<ServiceItem>();
    public DbSet<SocialLink> SocialLinks => Set<SocialLink>();
    public DbSet<FeaturedRoom> FeaturedRooms => Set<FeaturedRoom>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            Assembly.GetExecutingAssembly());

        ApplySoftDeleteFilters(modelBuilder);
    }

    public override async Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        ApplyAuditInfo();
        ApplySoftDelete();

        return await base.SaveChangesAsync(cancellationToken);
    }

    private void ApplyAuditInfo()
    {
        var entries = ChangeTracker
            .Entries<IAuditableEntity>();

        foreach (var entry in entries)
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = _dateTime.UtcNow;
                    entry.Entity.CreatedBy = _currentUser.UserId;
                    break;

                case EntityState.Modified:
                    entry.Entity.UpdatedAt = _dateTime.UtcNow;
                    entry.Entity.UpdatedBy = _currentUser.UserId;
                    break;
            }
        }
    }

    private void ApplySoftDelete()
    {
        var entries = ChangeTracker
            .Entries<ISoftDeletable>()
            .Where(e => e.State == EntityState.Deleted);

        foreach (var entry in entries)
        {
            entry.State = EntityState.Modified;
            entry.Entity.IsDeleted = true;
            entry.Entity.DeletedAt = _dateTime.UtcNow;
            entry.Entity.DeletedBy = _currentUser.UserId;
        }
    }

    private static void ApplySoftDeleteFilters(ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (!typeof(ISoftDeletable)
                    .IsAssignableFrom(entityType.ClrType))
                continue;

            var parameter = Expression
                .Parameter(entityType.ClrType, "e");

            var property = Expression
                .Property(parameter, nameof(ISoftDeletable.IsDeleted));

            var condition = Expression
                .Equal(property, Expression.Constant(false));

            var lambda = Expression.Lambda(condition, parameter);

            modelBuilder
                .Entity(entityType.ClrType)
                .HasQueryFilter(lambda);
        }
    }
}
