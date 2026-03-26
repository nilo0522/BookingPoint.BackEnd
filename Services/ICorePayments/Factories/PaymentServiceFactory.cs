using HotelBooking.API.Services.ICorePayments.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBooking.API.Services.ICorePayments.Factories
{
    public class PaymentServiceFactory
    {
        private readonly IServiceProvider _serviceProvider;

        public PaymentServiceFactory(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public IPaymentService GetPaymentService(string serviceId)
        {
            return serviceId.ToLower() switch
            {
                "merchant_one" or "icore" => _serviceProvider.GetRequiredService<ICOREPaymentService>(),
                _ => throw new NotSupportedException($"Payment service '{serviceId}' is not supported.")
            };
        }
    }
}
