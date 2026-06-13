namespace MovieTicketBookingSystem.Interfaces;

using MovieTicketBookingSystem.Models;

public interface ICustomerService
{
    List<Customer> GetAllCustomers();
    Customer? GetCustomerById(int customerId);
    void UpdateCustomerBalance(Customer customer);
}