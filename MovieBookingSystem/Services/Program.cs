using MovieTicketBookingSystem.Models;
using MovieTicketBookingSystem.Services;
using MovieTicketBookingSystem.Interfaces;
using MovieTicketBookingSystem.Exceptions;

namespace MovieTicketBookingSystem;

class Program
{
    private static IMovieService _movieService;
    private static ICustomerService _customerService;
    private static IBookingService _bookingService;
    private static IPaymentService? _paymentService;
    private static INotificationService _notificationService;

    static void Main(string[] args)
    {
        // Initialize services with Dependency Injection
        _movieService = new MovieService();
        _customerService = new CustomerService();
        _bookingService = new BookingService();
        _notificationService = new EmailNotificationService();

        Console.WriteLine("\n========================================");
        Console.WriteLine("Loading Master Data...");
        Console.WriteLine("========================================");
        
        Console.WriteLine($"\nMovies Available: {_movieService.GetAllMovies().Count}");
        Console.WriteLine($"Theaters Available: {GetTheatersCount()}");
        Console.WriteLine($"Shows Available: {GetShowsCount()}");
        Console.WriteLine($"Customers Available: {_customerService.GetAllCustomers().Count}");

        Console.WriteLine("\n========================================");
        Console.WriteLine("Master Data Loaded Successfully!");
        Console.WriteLine("========================================\n");

        bool running = true;
        
        while (running)
        {
            DisplayMainMenu();
            int option = GetValidIntegerInput("Choose Option: ");

            switch (option)
            {
                case 1:
                    ViewMovies();
                    break;
                case 2:
                    ViewCustomers();
                    break;
                case 3:
                    BookTicket();
                    break;
                case 4:
                    ViewBookingHistory();
                    break;
                case 5:
                    running = false;
                    Console.WriteLine("\n========================================");
                    Console.WriteLine("Application Closed");
                    Console.WriteLine("========================================");
                    break;
                default:
                    Console.WriteLine("\nInvalid option! Please choose 1-5.");
                    break;
            }
        }
    }

    private static void DisplayMainMenu()
    {
        Console.WriteLine("\n========================================");
        Console.WriteLine("MOVIE TICKET BOOKING SYSTEM");
        Console.WriteLine("========================================");
        Console.WriteLine("1. View Movies");
        Console.WriteLine("2. View Customers");
        Console.WriteLine("3. Book Ticket");
        Console.WriteLine("4. View Booking History");
        Console.WriteLine("5. Exit");
        Console.WriteLine("========================================");
    }

    private static void ViewMovies()
    {
        Console.WriteLine("\n========================================");
        Console.WriteLine("VIEW MOVIES");
        Console.WriteLine("========================================");

        var movies = _movieService.GetAllMovies();
        
        if (movies.Count == 0)
        {
            Console.WriteLine("No movies available.");
            return;
        }

        foreach (var movie in movies)
        {
            Console.WriteLine($"\n{movie.MovieId}. {movie.MovieName}");
            Console.WriteLine($"   Language : {movie.Language}");
            Console.WriteLine($"   Duration : {movie.Duration} mins");
            Console.WriteLine($"   Price : ₹{movie.TicketPrice}");
        }
        Console.WriteLine("\n========================================");
    }

    private static void ViewCustomers()
    {
        Console.WriteLine("\n========================================");
        Console.WriteLine("VIEW CUSTOMERS");
        Console.WriteLine("========================================");

        var customers = _customerService.GetAllCustomers();
        
        if (customers.Count == 0)
        {
            Console.WriteLine("No customers available.");
            return;
        }

        foreach (var customer in customers)
        {
            Console.WriteLine($"\n{customer.CustomerId}. {customer.CustomerName}");
            Console.WriteLine($"   Balance : ₹{customer.WalletBalance}");
        }
        Console.WriteLine("\n========================================");
    }

    private static void BookTicket()
    {
        Console.WriteLine("\n========================================");
        Console.WriteLine("BOOK TICKET");
        Console.WriteLine("========================================");

        // STEP 1: Select Customer
        int customerId = SelectCustomer();
        Customer? customer = _customerService.GetCustomerById(customerId);
        
        if (customer == null)
        {
            throw new BookingException(BookingException.ErrorType.InvalidCustomer);
        }

        // STEP 2: Select Movie
        int movieId = SelectMovie();
        Movie? movie = _movieService.GetMovieById(movieId);
        
        if (movie == null)
        {
            throw new BookingException(BookingException.ErrorType.InvalidMovie);
        }

        // STEP 3: Select Show
        int showId = SelectShow(movieId);
        Show? show = _bookingService.GetShowById(showId);
        
        if (show == null)
        {
            throw new BookingException(BookingException.ErrorType.InvalidShow);
        }

        // STEP 4: Enter Ticket Count
        int ticketCount = GetValidIntegerInput("Enter Ticket Count: ");
        
        if (ticketCount <= 0)
        {
            throw new BookingException(BookingException.ErrorType.InvalidTicketCount);
        }

        // STEP 5: Calculate Amount
        int amount = movie.TicketPrice * ticketCount;
        
        Console.WriteLine($"\nMovie Price = ₹{movie.TicketPrice}");
        Console.WriteLine($"Ticket Count = {ticketCount}");
        Console.WriteLine($"Amount = ₹{amount}");

        // STEP 6: Display Customer Balance
        Console.WriteLine($"\nCustomer Balance = ₹{customer.WalletBalance}");
        Console.WriteLine($"Required Amount = ₹{amount}");

        // STEP 7: Balance Validation
        if (customer.WalletBalance < amount)
        {
            throw new BookingException(BookingException.ErrorType.InsufficientBalance);
        }

        // STEP 8: Select Payment Method
        int paymentOption = GetValidIntegerInput("\n1. UPI\n2. Card\nChoose Option: ");
        
        _paymentService = paymentOption == 1 ? 
            new UpiPaymentService() : 
            new CardPaymentService();

        // STEP 9: Process Payment
        bool paymentSuccessful = _paymentService.ProcessPayment(amount);
        
        if (!paymentSuccessful)
        {
            Console.WriteLine("Payment failed!");
            return;
        }

        // STEP 10: Reduce Balance
        int remainingBalance = customer.WalletBalance - amount;
        customer.WalletBalance = remainingBalance;
        _customerService.UpdateCustomerBalance(customer);
        
        Console.WriteLine($"\nBefore: ₹{customer.WalletBalance + amount}");
        Console.WriteLine($"After: ₹{remainingBalance}");

        // STEP 11: Send Notification
        _notificationService.SendNotification("Booking Successful");

        // STEP 12: Save Booking
        Theater? theater = _bookingService.GetTheaterById(show.TheaterId);
        Booking booking = new Booking(customer, movie, show, ticketCount, amount, remainingBalance, theater?.TheaterName ?? "Unknown");
        _bookingService.SaveBooking(booking);

        // STEP 13: Display Success Message
        Console.WriteLine("\n========================================");
        Console.WriteLine("Booking Completed Successfully");
        Console.WriteLine("========================================");
    }

    private static int SelectCustomer()
    {
        Console.WriteLine("\nSTEP 1: Select Customer");
        Console.WriteLine("\nAvailable Customers:");

        var customers = _customerService.GetAllCustomers();
        foreach (var customer in customers)
        {
            Console.WriteLine($"{customer.CustomerId}. {customer.CustomerName}");
        }

        return GetValidIntegerInput("Choose Customer Id: ");
    }

    private static int SelectMovie()
    {
        Console.WriteLine("\nSTEP 2: Select Movie");
        Console.WriteLine("\n1. OG");
        Console.WriteLine("2. Pushpa 2");
        Console.WriteLine("3. Salaar");

        return GetValidIntegerInput("Choose Movie Id: ");
    }

    private static int SelectShow(int movieId)
    {
        Console.WriteLine("\nSTEP 3: Display Available Shows");

        var shows = _bookingService.GetShowsByMovieId(movieId);
        
        if (shows.Count == 0)
        {
            Console.WriteLine("No shows available for this movie.");
            return 0;
        }

        for (int i = 0; i < shows.Count; i++)
        {
            Console.WriteLine($"{shows[i].ShowId}. {shows[i].ShowTime}");
        }

        return GetValidIntegerInput("Choose Show Id: ");
    }

    private static void ViewBookingHistory()
    {
        Console.WriteLine("\n========================================");
        Console.WriteLine("VIEW BOOKING HISTORY");
        Console.WriteLine("========================================");

        string filePath = "Bookings/bookings.txt";
        
        if (!File.Exists(filePath))
        {
            Console.WriteLine("No bookings found.");
            return;
        }

        var content = File.ReadAllText(filePath);
        Console.WriteLine(content);
        Console.WriteLine("========================================");
    }

    private static int GetValidIntegerInput(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            
            if (int.TryParse(input, out int result))
            {
                return result;
            }
            
            Console.WriteLine("Invalid input! Please enter a number.");
        }
    }

    private static int GetTheatersCount()
    {
        string filePath = "Data/theaters.txt";
        if (!File.Exists(filePath)) return 0;
        return File.ReadAllLines(filePath).Count(line => !string.IsNullOrWhiteSpace(line));
    }

    private static int GetShowsCount()
    {
        string filePath = "Data/shows.txt";
        if (!File.Exists(filePath)) return 0;
        return File.ReadAllLines(filePath).Count(line => !string.IsNullOrWhiteSpace(line));
    }
}