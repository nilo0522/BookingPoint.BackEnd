using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace HotelBooking.API.Services.DTO.UserPayment
{
    public class PaymentRequest
    {
        [JsonPropertyName("amount")]
        public string Amount { get; set; }
        [JsonPropertyName("by_method")]
        public string ByMethod { get; set; }
        [JsonPropertyName("callback_url")]
        public string CallbackUrl { get; set; }
        [JsonPropertyName("currency")]
        public string Currency { get; set; }
        [JsonPropertyName("customer")]
        public CustomerPayment Customer { get; set; }
        [JsonPropertyName("operation_id")]
        public string OperationId { get; set; }
        [JsonPropertyName("passwork")]
        public string Passwork { get; set; }
        [JsonPropertyName("payment_id")]
        public string PaymentId { get; set; }
        [JsonPropertyName("return_url")]
        public string ReturnUrl { get; set; }
        [JsonPropertyName("service_id")]
        public string ServiceId { get; set; }
        [JsonPropertyName("signature")]
        public string Signature { get; set; }
    }

    public class CustomerPayment
    {
        [JsonPropertyName("account_number")]
        public string Account_Number { get; set; }
        [JsonPropertyName("address")]
        public string Address { get; set; }
        [JsonPropertyName("email")]
        public string Email { get; set; }
        [JsonPropertyName("name")]
        public string Name { get; set; }
        [JsonPropertyName("phone_number")]
        public string Phone_Number { get; set; }
        [JsonPropertyName("remark")]
        public string Remark { get; set; }
    }


    public class CustomerPaymentRequest
    {
        [JsonPropertyName("by_method")]
        public string By_Method { get; set; }
        [JsonPropertyName("amount")]
        public decimal Amount { get; set; }
        [JsonPropertyName("customer")]
        public CustomerPayment Customer { set; get; }
    }
}
