using System;

namespace HotelBooking.API.Services.Constant.UserPayments;

public enum PaymentAppModule
{
    KITCHENETTE,
    FOOD,
    EMERGENCY_SUBSCRIPTION,
    EMERGENCY_BILLING
}

public class PaymentAppModuleConstant
{
    public const string KITCHENETTE = "KITCHENETTE";
    public const string FOOD = "FOOD";
    public const string EMERGENCY_SUBSCRIPTION = "EMERGENCY_SUBSCRIPTION";
    public const string EMERGENCY_BILLING = "EMERGENCY_BILLING";
}