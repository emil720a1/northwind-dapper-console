using DatabaseLab31.Models;
using Dapper;

namespace DatabaseLab31;

public class CustomerRepository : BaseRepository, ICustomerRepository
{
    public CustomerRepository(string connectionString)
        : base(connectionString)
    {
    }

    public async Task<int> CreateAsync(string customerId, string companyName)
    {
        await using var connection = await CreateOpenConnectionAsync();

        string sql = """
                     INSERT INTO customers (CustomerID, CompanyName)
                     VALUES (@customerId, @companyName)
                     """;

        return await connection.ExecuteAsync(sql, new
        {
            customerId,
            companyName
        });
    }

    public async Task<Customer?> GetByIdAsync(string customerId)
    {
        await using var connection = await
            CreateOpenConnectionAsync();

        string sql = """
                     SELECT CustomerId, CompanyName, Country
                     FROM customers
                     WHERE CustomerId = @customerId
                     """;

        return await connection.QueryFirstOrDefaultAsync<Customer>(
            sql,
            new { customerId });
    }

    public async Task<IEnumerable<Customer>> GetAllAsync()
    {
        await using var connection = await CreateOpenConnectionAsync();

        string sql = """
                     SELECT CustomerId, CompanyName, Country
                     FROM customers
                     ORDER BY CompanyName
                     """;

        return await connection.QueryAsync<Customer>(sql);
    }

    public async Task<int> UpdateAsync(string customerId, string companyName)
    {
        await using var connection = await CreateOpenConnectionAsync();

        string sql = """
                     UPDATE customers
                     SET CompanyName = @companyName
                     WHERE CustomerId = @customerId
                     """;

        return await connection.ExecuteAsync(sql, new
        {
            customerId,
            companyName
        });
    }

    public async Task<int> DeleteAsync(string customerId)
    {
        await using var connection = await CreateOpenConnectionAsync();

        string sql = """
                     DELETE FROM customers
                     WHERE CustomerId = @customerID
                     """;

        return await connection.ExecuteAsync(sql, new
        {
            customerId
        });
    }

    public async Task<IEnumerable<Customer>> GetByCountryAsync(string country)
    {
        await using var connection = await CreateOpenConnectionAsync();

        string sql = """
                     SELECT CustomerId, CompanyName, Country
                     FROM customers
                     WHERE Country = @country
                     ORDER BY CompanyName
                     """;

        return await connection.QueryAsync<Customer>(sql, new
        {
            country
        });
    }

    public async Task<IEnumerable<OrderWithCustomer>> GetOrdersWithCustomersAsync()
    {
        await using var connection = await CreateOpenConnectionAsync();

        string sql = """
                     SELECT orders.OrderID, customers.CompanyName
                     FROM orders
                     JOIN customers ON orders.CustomerID = customers.CustomerID
                     ORDER BY orders.OrderID
                     LIMIT 10
                     """;

        return await connection.QueryAsync<OrderWithCustomer>(sql);
    }

    public async Task<IEnumerable<CustomerCountByCountry>> GetCustomerCountByCountryAsync()
    {
        await using var connection = await CreateOpenConnectionAsync();

        string sql = """
                     SELECT Country, COUNT(*) AS CustomerCount
                     FROM customers
                     GROUP BY Country
                     ORDER BY CustomerCount DESC
                     """;

        return await connection.QueryAsync<CustomerCountByCountry>(sql);
    }
}