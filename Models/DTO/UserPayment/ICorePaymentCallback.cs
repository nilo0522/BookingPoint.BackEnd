using System.Text.Json.Serialization;

namespace HotelBooking.API.Services.DTO.UserPayment
{
    public class ICorePaymentCallback
    {
        [JsonPropertyName("external_id")]
        public string ExternalId { get; set; }

        [JsonPropertyName("operation_id")]
        public string OperationId { get; set; }

        [JsonPropertyName("payment_method")]
        public string PaymentMethod { get; set; }

        [JsonPropertyName("amount")]
        public string Amount { get; set; }

        [JsonPropertyName("currency")]
        public string Currency { get; set; }

        [JsonPropertyName("fee_amount")]
        public string FeeAmount { get; set; }

        [JsonPropertyName("operation")]
        public ICorePaymentOperation Operation { get; set; }

        [JsonPropertyName("customer")]
        public ICorePaymentCustomer Customer { get; set; }

        [JsonPropertyName("signature")]
        public string Signature { get; set; }
    }

    public class ICorePaymentOperation
    {
        [JsonPropertyName("status")]
        public string Status { get; set; }

        [JsonPropertyName("error_code")]
        public string ErrorCode { get; set; }

        [JsonPropertyName("error_message")]
        public string ErrorMessage { get; set; }
    }

    public class ICorePaymentCustomer
    {
        [JsonPropertyName("account_number")]
        public string AccountNumber { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("email")]
        public string Email { get; set; }

        [JsonPropertyName("address")]
        public string Address { get; set; }

        [JsonPropertyName("phone_number")]
        public string PhoneNumber { get; set; }

        [JsonPropertyName("remark")]
        public string Remark { get; set; }
    }


    public class PaymentResponse
    {
        [JsonPropertyName("trans_id")]
        public string Trans_Id { get; set; }

        [JsonPropertyName("external_id")]
        public string External_Id { get; set; }

        [JsonPropertyName("operation_id")]
        public string Operation_Id { get; set; }
        [JsonPropertyName("instapay_ref_no")] 
        public string Instapay_Ref_No { get; set; }

        [JsonPropertyName("payment_method")]
        public string Payment_Method { get; set; }

        [JsonPropertyName("amount")]
        public int Amount { get; set; }

        [JsonPropertyName("amount_major_unit")]
        public decimal Amount_Major_Unit { get; set; }

        [JsonPropertyName("currency")]
        public string Currency { get; set; }

        [JsonPropertyName("fee_amount")]
        public int Fee_Amount { get; set; }

        [JsonPropertyName("operation")]
        public OperationDetails Operation { get; set; }

        [JsonPropertyName("customer")]
        public CustomerDetails Customer { get; set; }

        [JsonPropertyName("timestamp")]
        public string Timestamp { get; set; }

        [JsonPropertyName("signature")]
        public string Signature { get; set; }
    }

    public class OperationDetails
    {
        [JsonPropertyName("status")]
        public string Status { get; set; }

        [JsonPropertyName("error_code")]
        public string? Error_Code { get; set; }

        [JsonPropertyName("error_message")]
        public string? Error_Message { get; set; }
    }

    public class CustomerDetails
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

    public class CheckPaymentStatus
    {
        [JsonPropertyName("status")]
        public string Status { get; set; }
        [JsonPropertyName("amount")]
        public string Amount { get; set; }
        [JsonPropertyName("operation_id")]
        public string Operation_Id { get; set; }

        [JsonPropertyName("payment_method")]
        public string PaymentMethod { get; set; }
    }
}
