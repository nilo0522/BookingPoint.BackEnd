using System.Text.Json.Serialization;

namespace HotelBooking.API.Services.Constant.UserPayments
{
    public enum ICoreErrorCode
    {
        AuthenticationFailed = 2005,
        InvalidSignature = 2041,
        ServiceIdNotFound = 2043,
        PaymentNotFound = 3004,
        ProviderNotFound = 3006,
        BankNotFound = 3007,
        MethodNotFound = 3008,
        ProviderError = 3012,
        AmountLimitExceeded = 6001,
        AmountTooLow = 6002,
        InvalidCallbackToken = 7008,
        MustBeAlphaNumeric = 7009
    }

    public static class ICoreErrorMessages
    {
        public static string GetMessage(ICoreErrorCode code) => code switch
        {
            ICoreErrorCode.AuthenticationFailed => "Authentication Failed.",
            ICoreErrorCode.InvalidSignature => "Invalid Signature.",
            ICoreErrorCode.ServiceIdNotFound => "Service ID not found.",
            ICoreErrorCode.PaymentNotFound => "Payment not found.",
            ICoreErrorCode.ProviderNotFound => "Provider not found.",
            ICoreErrorCode.BankNotFound => "Bank not found.",
            ICoreErrorCode.MethodNotFound => "Method not found.",
            ICoreErrorCode.ProviderError => "Cannot process transaction because of error on the provider side.",
            ICoreErrorCode.AmountLimitExceeded => "Payment amount limit exceeded.",
            ICoreErrorCode.AmountTooLow => "Payment amount less than minimal amount.",
            ICoreErrorCode.InvalidCallbackToken => "Invalid Callback Token.",
            ICoreErrorCode.MustBeAlphaNumeric => "Value must be Alpha Numeric.",
            _ => "Unknown error."
        };
    }

    public enum ICorePaymentStatus
    {
        AwaitingRedirect,
        Processing,
        Success,
        Fail,
        Expired
    }

    public class Operation
    {
        public string Status { get; set; }
        public string Error_Code { get; set; }
        public string Error_Message { get; set; }
        public string Provider_Error_Message { get; set; }
    }

    public class Request
    {
        public string Status { get; set; }
        public int Error_Code { get; set; }
        public string Error_Message { get; set; }
    }

    public class ICorePaymentResponse
    {
        public string Trans_Id { get; set; }
        public string External_Id { get; set; }
        public string Operation_Id { get; set; }
        public string Redirect_Url { get; set; }
        public string Qr_Content { get; set; }
        public Operation Operation { get; set; }
        public Request Request { get; set; }
        public string Timestamp { get; set; }
        public string Signature { get; set; }
    }
}
