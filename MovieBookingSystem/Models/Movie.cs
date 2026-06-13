namespace MovieTicketBookingSystem.Models;

public class Movie
{
    public int MovieId { get; set; }
    public string MovieName { get; set; } = "";
    public string Language { get; set; } = "";
    public int Duration { get; set; }
    public int TicketPrice { get; set; }

    public Movie(int movieId, string movieName, string language, int duration, int ticketPrice)
    {
        MovieId = movieId;
        MovieName = movieName;
        Language = language;
        Duration = duration;
        TicketPrice = ticketPrice;
    }
}