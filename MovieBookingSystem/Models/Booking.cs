namespace MovieTicketBookingSystem.Models;

public class Booking
{
    public int BookingId { get; set; }
    public Customer Customer { get; set; } = null!;
    public Movie Movie { get; set; } = null!;
    public Show Show { get; set; } = null!;
    public int TicketCount { get; set; }
    public int Amount { get; set; }
    public DateTime BookingDate { get; set; }
    public int RemainingBalance { get; set; }
    public string Theater { get; set; } = "";

    public Booking(Customer customer, Movie movie, Show show, int ticketCount, int amount, int remainingBalance, string theater)
    {
        BookingId = GenerateBookingId();
        Customer = customer;
        Movie = movie;
        Show = show;
        TicketCount = ticketCount;
        Amount = amount;
        BookingDate = DateTime.Now;
        RemainingBalance = remainingBalance;
        Theater = theater;
    }

    private static int GenerateBookingId()
    {
        return new Random().Next(1000, 9999);
    }
}