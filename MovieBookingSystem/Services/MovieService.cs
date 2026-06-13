namespace MovieTicketBookingSystem.Services;

using MovieTicketBookingSystem.Models;
using MovieTicketBookingSystem.Interfaces;

public class MovieService : IMovieService
{
    private List<Movie> _movies = new();

    public MovieService()
    {
        LoadMovies();
    }

    private void LoadMovies()
    {
        string filePath = "Data/movies.txt";
        
        if (!File.Exists(filePath))
        {
            Console.WriteLine("Movies file not found!");
            return;
        }

        var lines = File.ReadAllLines(filePath);
        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            
            var parts = line.Split('|');
            if (parts.Length == 5)
            {
                var movie = new Movie(
                    int.Parse(parts[0]),
                    parts[1],
                    parts[2],
                    int.Parse(parts[3]),
                    int.Parse(parts[4])
                );
                _movies.Add(movie);
            }
        }
    }

    public List<Movie> GetAllMovies()
    {
        return _movies;
    }

    public Movie? GetMovieById(int movieId)
    {
        return _movies.FirstOrDefault(m => m.MovieId == movieId);
    }
}