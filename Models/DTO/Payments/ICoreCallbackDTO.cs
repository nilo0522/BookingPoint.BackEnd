using System.Text.Json.Serialization;

namespace HotelBooking.API.Models.DTO.Payments;

public class ICorePaymentCallback
{
    [JsonPropertyName("external_id")]
    public string? ExternalId { get; set; }

    [JsonPropertyName("operation_id")]
    public string? OperationId { get; set; }

    [JsonPropertyName("payment_method")]
    public string? PaymentMethod { get; set; }

    [JsonPropertyName("amount")]
    public string? Amount { get; set; }

    [JsonPropertyName("currency")]
    public string? Currency { get; set; }

    [JsonPropertyName("fee_amount")]
    public string? FeeAmount { get; set; }

    [JsonPropertyName("operation")]
    public ICoreCallbackOperation? Operation { get; set; }

    [JsonPropertyName("customer")]
    public ICoreCallbackCustomer? Customer { get; set; }

    [JsonPropertyName("signature")]
    public string? Signature { get; set; }
}

public class ICoreCallbackOperation
{
    [JsonPropertyName("status")]
    public string? Status { get; set; }

    [JsonPropertyName("error_code")]
    public string? ErrorCode { get; set; }

    [JsonPropertyName("error_message")]
    public string? ErrorMessage { get; set; }
}

public class ICoreCallbackCustomer
{
    [JsonPropertyName("account_number")]
    public string? AccountNumber { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("email")]
    public string? Email { get; set; }

    [JsonPropertyName("address")]
    public string? Address { get; set; }

    [JsonPropertyName("phone_number")]
    public string? PhoneNumber { get; set; }

    [JsonPropertyName("remark")]
    public string? Remark { get; set; }
}
