using System.Text;
using System.Text.Json;
using HotelBooking.API.Models.DTO.Payments;
using HotelBooking.API.Services.Helpers;
using Microsoft.Extensions.Configuration;

namespace HotelBooking.API.Services.ICorePayments;

public class ICOREPaymentService : IPaymentService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _config;

    public ICOREPaymentService(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;
        _config = config;
    }

    public async Task<ICorePaymentResponse> ProcessPaymentAsync(PaymentRequest request)
    {
        var baseUrl     = _config["PAYMENT_ICORE_BASEURL"]    ?? throw new InvalidOperationException("PAYMENT_ICORE_BASEURL is not configured.");
        var password    = _config["PAYMENT_ICORE_PASSWORD"]   ?? throw new InvalidOperationException("PAYMENT_ICORE_PASSWORD is not configured.");
        var serviceId   = _config["PAYMENT_ICORE_SERVICEID"]  ?? throw new InvalidOperationException("PAYMENT_ICORE_SERVICEID is not configured.");
        var secretKey   = _config["PAYMENT_ICORE_SECRET_KEY"] ?? throw new InvalidOperationException("PAYMENT_ICORE_SECRET_KEY is not configured.");
        var callbackUrl = _config["PAYMENT_CALLBACK_URL"]     ?? throw new InvalidOperationException("PAYMENT_CALLBACK_URL is not configured.");
        var returnUrl   = _config["PAYMENT_RETURN_URL"]       ?? throw new InvalidOperationException("PAYMENT_RETURN_URL is not configured.");

        request.ServiceId   = serviceId;
        request.CallbackUrl = callbackUrl;
        request.ReturnUrl   = returnUrl;
        request.Passwork    = password;

        var snakeOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
            WriteIndented = true
        };

        var jsonForSigning = JsonSerializer.Serialize(request, snakeOptions);
        var rawString = PaymentHelper.ConcatValues(jsonForSigning);
        request.Signature = PaymentHelper.GenerateSha256Signature(rawString, secretKey);

        var jsonRequest = JsonSerializer.Serialize(request, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
        });

        var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");
        var httpResponse = await _httpClient.PostAsync($"{baseUrl}/pay", content);
        var responseBody = await httpResponse.Content.ReadAsStringAsync();

        var deserializeOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
            PropertyNameCaseInsensitive = true
        };

        var paymentResponse = JsonSerializer.Deserialize<ICorePaymentResponse>(responseBody, deserializeOptions)
            ?? throw new InvalidOperationException("Failed to deserialize iCore payment response.");

        return paymentResponse;
    }
}
