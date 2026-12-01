using DatabaseLab31.Models;

namespace DatabaseLab31;

public interface ICustomerRepository
{
    Task<int> CreateAsync(string customerId, string companyName);

    Task<Customer?> GetByIdAsync(string customerId);

    Task<IEnumerable<Customer>> GetAllAsync();

    Task<int> UpdateAsync(string customerId, string companyName);

    Task<int> DeleteAsync(string customerId);

    Task<IEnumerable<Customer>> GetByCountryAsync(string country);

    Task<IEnumerable<OrderWithCustomer>> GetOrdersWithCustomersAsync();

    Task<IEnumerable<CustomerCountByCountry>> GetCustomerCountByCountryAsync();
}