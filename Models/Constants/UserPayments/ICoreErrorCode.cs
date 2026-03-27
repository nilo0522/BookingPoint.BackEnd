namespace HotelBooking.API.Services.ICorePayments;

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
