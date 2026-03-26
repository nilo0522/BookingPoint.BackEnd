using System;

namespace HotelBooking.API.Services.DTO.Customer;

public class GetCustomerPaymentDTO
{
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public DateTimeOffset DateCreated { get; set; }
    public string PaymentMethod { get; set; }
    public string TimeStamp { get; set; }
    public string Remark { get; set; }
    public string PaymentStatus { get; set; }
}
