namespace MovieTicketBookingSystem.Interfaces;

using MovieTicketBookingSystem.Models;

public interface IBookingService
{
    List<Booking> GetAllBookings();
    void SaveBooking(Booking booking);
    Show? GetShowById(int showId);
    Theater? GetTheaterById(int theaterId);
    List<Show> GetShowsByMovieId(int movieId);
}