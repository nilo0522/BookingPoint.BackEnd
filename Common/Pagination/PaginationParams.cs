namespace HotelBooking.API.Common.Pagination;

public sealed record PaginationParams
{
    private const int MaxPageSize = 50;

    public int Page { get; init; } = 1;

    private readonly int _pageSize = 10;
    public int PageSize
    {
        get => _pageSize;
        init => _pageSize = value > MaxPageSize ? MaxPageSize : value;
    }
}
