using HotelBooking.API.Services.Helpers;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Services.Constant.UserPayments;
using HotelBooking.API.Services.DTO.UserPayment;
using HotelBooking.API.Services.ICorePayments.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;



namespace HotelBooking.API.Services.ICorePayments
{
    public class ICOREPaymentService : IPaymentService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;
        private readonly AppDbContext _context;

        public ICOREPaymentService(HttpClient httpClient, 
            IConfiguration config,
            AppDbContext context)
        {
            _httpClient = httpClient;
            _config = config;
            _context = context;
        }

        public async Task<ICorePaymentResponse> ProcessPaymentAsync(PaymentRequest request)
        {
            string actualPaymentResult = string.Empty;
      
            string icoreBaseUrl = _config["PAYMENT_ICORE_BASEURL"]!;
            string icoreUserName = _config["PAYMENT_ICORE_USERNAME"]!;
            string icorePasswork = _config["PAYMENT_ICORE_PASSWORD"]!;
            string icoreServiceId = _config["PAYMENT_ICORE_SERVICEID"]!;
            string icoreSecretKey = _config["PAYMENT_ICORE_SECRET_KEY"]!;
            string icoreMerchantName = _config["PAYMENT_ICORE_MERCHANT_NAME"]!;
            string repointCbURL = _config["REPONT_PAYMENT_CALLBACK_URL"]!;
            string repointReturnURL = _config["REPONT_PAYMENT_RETURN_URL"]!;

            if (string.IsNullOrEmpty(icoreBaseUrl)) throw new ArgumentNullException("Payment iCore Base Url not found!");
            if (string.IsNullOrEmpty(icoreUserName)) throw new ArgumentNullException("Payment iCore Username not found!");
            if (string.IsNullOrEmpty(icorePasswork)) throw new ArgumentNullException("Payment iCore Passwork not found!");
            if (string.IsNullOrEmpty(icoreServiceId)) throw new ArgumentNullException("Payment iCore Service ID not found!");
            if (string.IsNullOrEmpty(icoreSecretKey)) throw new ArgumentNullException("Payment iCore SecretKey not found!");
            if (string.IsNullOrEmpty(repointCbURL)) throw new ArgumentNullException("Payment RePoint Callback Url not found!");
            if (string.IsNullOrEmpty(repointReturnURL)) throw new ArgumentNullException("Payment RePoint Return Url not found!");

            request.ServiceId = icoreServiceId;
            request.CallbackUrl = repointCbURL;
            request.ReturnUrl = repointReturnURL;
            request.Passwork = icorePasswork;
            string jsonString = System.Text.Json.JsonSerializer.Serialize(request, new JsonSerializerOptions
            {
                WriteIndented = true
            });
            string rawString = PaymentHelper.ConcatValues(jsonString);
            request.Signature = PaymentHelper.GenerateSha256Signature(rawString, icoreSecretKey);

            var jsonRequest = System.Text.Json.JsonSerializer.Serialize(request, new System.Text.Json.JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
                WriteIndented = false
            });

            var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{icoreBaseUrl}/pay", content);
            string result = await response.Content.ReadAsStringAsync();
            var paymentResponse = JsonConvert.DeserializeObject<ICorePaymentResponse>(result);
 
            if (paymentResponse == null)
                throw new Exception("Failed to deserialize iCore payment response.");

            if (paymentResponse.Request != null && Enum.IsDefined(typeof(ICoreErrorCode), paymentResponse.Request.Error_Code))
            {
                var errorCode = (ICoreErrorCode)paymentResponse.Request.Error_Code;
                var errorMessage = ICoreErrorMessages.GetMessage(errorCode);
            }

            if (paymentResponse.Operation != null &&
                !string.IsNullOrWhiteSpace(paymentResponse.Operation.Error_Code) &&
                Enum.TryParse<ICoreErrorCode>(paymentResponse.Operation.Error_Code, out var opErrorCode))
            {
                var errorMessage = ICoreErrorMessages.GetMessage(opErrorCode);
            }

            string statusToCheck = paymentResponse.Operation?.Status ?? paymentResponse.Request?.Status!;

            if (!string.IsNullOrWhiteSpace(statusToCheck))
            {
                string normalizedStatus = statusToCheck.Replace("-", "", StringComparison.OrdinalIgnoreCase);

                if (Enum.TryParse<ICorePaymentStatus>(normalizedStatus, true, out var paymentStatus))
                {
                    string statusDescription = paymentStatus switch
                    {
                        ICorePaymentStatus.AwaitingRedirect => "Waiting for redirection",
                        ICorePaymentStatus.Processing => "Payment is processing",
                        ICorePaymentStatus.Success => "Payment successful",
                        ICorePaymentStatus.Fail => "Payment failed",
                        ICorePaymentStatus.Expired => "Payment expired",
                        _ => "Unknown status"
                    };

                   actualPaymentResult = $"{paymentStatus} - {statusDescription}";
                }
            }

            paymentResponse.Signature = request.Signature;
            return paymentResponse;
        }

       

        public static class ICorePaymentStatusDescriptions
        {
            public static string GetDescription(ICorePaymentStatus status) => status switch
            {
                ICorePaymentStatus.AwaitingRedirect => "Payment is waiting to be redirected.",
                ICorePaymentStatus.Processing => "Payment is processing.",
                ICorePaymentStatus.Success => "Payment has been successfully paid.",
                ICorePaymentStatus.Fail => "Payment has been tagged failed by provider.",
                ICorePaymentStatus.Expired => "Payment has been expired.",
                _ => "Unknown status."
            };
        }
    }
}
