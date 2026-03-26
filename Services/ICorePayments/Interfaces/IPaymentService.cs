using HotelBooking.API.Services.Constant.UserPayments;
using HotelBooking.API.Services.DTO.UserPayment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBooking.API.Services.ICorePayments.Interfaces
{
    public interface IPaymentService
    {
        Task<ICorePaymentResponse> ProcessPaymentAsync(PaymentRequest request);
    }
}
