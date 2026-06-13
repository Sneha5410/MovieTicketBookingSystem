namespace MovieTicketBookingSystem.Interfaces;

public interface IPaymentService
{
    bool ProcessPayment(int amount);
    string PaymentType { get; }
}