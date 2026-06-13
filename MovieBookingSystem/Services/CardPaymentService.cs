namespace MovieTicketBookingSystem.Services;

using MovieTicketBookingSystem.Interfaces;

public class CardPaymentService : IPaymentService
{
    public string PaymentType => "Card";

    public bool ProcessPayment(int amount)
    {
        Console.WriteLine($"\nCard Payment Successful : ₹{amount}");
        return true;
    }
}