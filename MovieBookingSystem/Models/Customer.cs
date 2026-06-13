namespace MovieTicketBookingSystem.Models;

public class Customer
{
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = "";
    public int WalletBalance { get; set; }

    public Customer(int customerId, string customerName, int walletBalance)
    {
        CustomerId = customerId;
        CustomerName = customerName;
        WalletBalance = walletBalance;
    }
}