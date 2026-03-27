namespace HotelBooking.API.Services.ICorePayments;

public sealed class ICorePaymentResponse
{
    public string? TransId { get; set; }
    public string? ExternalId { get; set; }
    public string? OperationId { get; set; }
    public string? RedirectUrl { get; set; }
    public string? QrContent { get; set; }
    public string? Timestamp { get; set; }
    public string? Signature { get; set; }
    public ICoreOperation? Operation { get; set; }
    public ICoreRequest? Request { get; set; }
}

public sealed class ICoreOperation
{
    public string? Status { get; set; }
    public string? ErrorCode { get; set; }
    public string? ErrorMessage { get; set; }
    public string? ProviderErrorMessage { get; set; }
}

public sealed class ICoreRequest
{
    public string? Status { get; set; }
    public int ErrorCode { get; set; }
    public string? ErrorMessage { get; set; }
}
