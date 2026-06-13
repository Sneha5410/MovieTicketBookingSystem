namespace MovieTicketBookingSystem.Exceptions;

public class BookingException : Exception
{
    public enum ErrorType
    {
        InvalidCustomer,
        InvalidMovie,
        InvalidShow,
        InvalidTicketCount,
        InsufficientBalance
    }

    public ErrorType Error { get; }

    public BookingException(ErrorType error) : base(GetErrorMessage(error))
    {
        Error = error;
    }

    private static string GetErrorMessage(ErrorType error)
    {
        switch (error)
        {
            case ErrorType.InvalidCustomer:
                return "Invalid Customer";
            case ErrorType.InvalidMovie:
                return "Invalid Movie";
            case ErrorType.InvalidShow:
                return "Invalid Show";
            case ErrorType.InvalidTicketCount:
                return "Invalid Ticket Count";
            case ErrorType.InsufficientBalance:
                return "Insufficient Balance";
            default:
                return "Booking Error";
        }
    }
}