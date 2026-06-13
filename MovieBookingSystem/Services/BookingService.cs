namespace MovieTicketBookingSystem.Services;

using MovieTicketBookingSystem.Models;
using MovieTicketBookingSystem.Interfaces;

public class BookingService : IBookingService
{
    private List<Booking> _bookings = new();
    private List<Show> _shows = new();
    private List<Theater> _theaters = new();

    public BookingService()
    {
        LoadShows();
        LoadTheaters();
        LoadBookings();
    }

    private void LoadShows()
    {
        string filePath = "Data/shows.txt";
        
        if (!File.Exists(filePath)) return;

        var lines = File.ReadAllLines(filePath);
        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            
            var parts = line.Split('|');
            if (parts.Length == 4)
            {
                var show = new Show(
                    int.Parse(parts[0]),
                    int.Parse(parts[1]),
                    int.Parse(parts[2]),
                    parts[3]
                );
                _shows.Add(show);
            }
        }
    }

    private void LoadTheaters()
    {
        string filePath = "Data/theaters.txt";
        
        if (!File.Exists(filePath)) return;

        var lines = File.ReadAllLines(filePath);
        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            
            var parts = line.Split('|');
            if (parts.Length == 3)
            {
                var theater = new Theater(
                    int.Parse(parts[0]),
                    parts[1],
                    parts[2]
                );
                _theaters.Add(theater);
            }
        }
    }

    private void LoadBookings()
    {
        string filePath = "Bookings/bookings.txt";
        
        if (!File.Exists(filePath)) return;

        // For now, we just load the file exists check
        // Full parsing can be added if needed
    }

    public List<Booking> GetAllBookings()
    {
        return _bookings;
    }

    public void SaveBooking(Booking booking)
    {
        string directory = "Bookings";
        string filePath = "Bookings/bookings.txt";

        Directory.CreateDirectory(directory);

        var bookingText = $"Customer : {booking.Customer.CustomerName}\n" +
                         $"Movie : {booking.Movie.MovieName}\n" +
                         $"Theater : {booking.Theater}\n" +
                         $"Show : {booking.Show.ShowTime}\n" +
                         $"Tickets : {booking.TicketCount}\n" +
                         $"Amount : {booking.Amount}\n" +
                         $"Remaining Balance : {booking.RemainingBalance}\n" +
                         $"Date : {booking.BookingDate.ToString("yyyy-MM-dd")}\n" +
                         $"----------------------------------------\n";

        File.AppendAllText(filePath, bookingText);
        _bookings.Add(booking);
    }

    public Show? GetShowById(int showId)
    {
        return _shows.FirstOrDefault(s => s.ShowId == showId);
    }

    public Theater? GetTheaterById(int theaterId)
    {
        return _theaters.FirstOrDefault(t => t.TheaterId == theaterId);
    }

    public List<Show> GetShowsByMovieId(int movieId)
    {
        return _shows.Where(s => s.MovieId == movieId).ToList();
    }
}