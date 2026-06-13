namespace MovieTicketBookingSystem.Services;

using MovieTicketBookingSystem.Interfaces;

public class EmailNotificationService : INotificationService
{
    public void SendNotification(string message)
    {
        Console.WriteLine($"\nEmail Sent : {message}");
    }
}