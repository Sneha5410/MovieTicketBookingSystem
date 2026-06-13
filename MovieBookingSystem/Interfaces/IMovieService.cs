namespace MovieTicketBookingSystem.Interfaces;

using MovieTicketBookingSystem.Models;

public interface IMovieService
{
    List<Movie> GetAllMovies();
    Movie? GetMovieById(int movieId);
}