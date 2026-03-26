using System;

namespace HotelBooking.API.Services.DTO.Customer;

public class CreateCustomerPaymentDTO
{
    public int CustomerId { get; set; }
    public int OrderId { get; set; }
    public string PaymentMethod { get; set; }
    public string PaymentStatus { get; set; }
    public decimal PaidAmount { get; set; }
    public int CustomerPaymentId { get; set; }
}
