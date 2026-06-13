namespace MovieTicketBookingSystem.Services;

using MovieTicketBookingSystem.Interfaces;

public class UpiPaymentService : IPaymentService
{
    public string PaymentType => "UPI";

    public bool ProcessPayment(int amount)
    {
        Console.WriteLine($"\nUPI Payment Successful : ₹{amount}");
        return true;
    }
}