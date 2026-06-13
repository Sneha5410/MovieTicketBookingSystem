namespace MovieTicketBookingSystem.Services;

using MovieTicketBookingSystem.Models;
using MovieTicketBookingSystem.Interfaces;

public class CustomerService : ICustomerService
{
    private List<Customer> _customers = new();

    public CustomerService()
    {
        LoadCustomers();
    }

    private void LoadCustomers()
    {
        string filePath = "Data/customers.txt";
        
        if (!File.Exists(filePath))
        {
            Console.WriteLine("Customers file not found!");
            return;
        }

        var lines = File.ReadAllLines(filePath);
        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            
            var parts = line.Split('|');
            if (parts.Length == 3)
            {
                var customer = new Customer(
                    int.Parse(parts[0]),
                    parts[1],
                    int.Parse(parts[2])
                );
                _customers.Add(customer);
            }
        }
    }

    public List<Customer> GetAllCustomers()
    {
        return _customers;
    }

    public Customer? GetCustomerById(int customerId)
    {
        return _customers.FirstOrDefault(c => c.CustomerId == customerId);
    }

    public void UpdateCustomerBalance(Customer customer)
    {
        var existingCustomer = _customers.FirstOrDefault(c => c.CustomerId == customer.CustomerId);
        if (existingCustomer != null)
        {
            existingCustomer.WalletBalance = customer.WalletBalance;
        }
        
        // Update the file
        string filePath = "Data/customers.txt";
        var lines = File.ReadAllLines(filePath);
        var updatedLines = new List<string>();
        
        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var parts = line.Split('|');
            if (parts.Length == 3 && int.Parse(parts[0]) == customer.CustomerId)
            {
                updatedLines.Add($"{customer.CustomerId}|{customer.CustomerName}|{customer.WalletBalance}");
            }
            else
            {
                updatedLines.Add(line);
            }
        }
        
        File.WriteAllLines(filePath, updatedLines);
    }
}