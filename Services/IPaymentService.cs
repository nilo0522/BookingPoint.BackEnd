using HotelBooking.API.Models.DTO.Payments;
using HotelBooking.API.Services.ICorePayments;

namespace HotelBooking.API.Services;

public interface IPaymentService
{
    Task<ICorePaymentResponse> ProcessPaymentAsync(PaymentRequest request);
}
