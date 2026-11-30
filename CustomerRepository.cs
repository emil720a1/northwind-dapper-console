using MySqlConnector;

namespace DatabaseLab31;

public class CustomerRepository
{
    private readonly string _connectionString;

    public CustomerRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public int Create(string customerId, string companyName)
    {
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();

        string sql = """
                     INSERT INTO customers (CustomerID, CompanyName)
                     VALUES (@id, @name)
                     """;

        using var command = new MySqlCommand(sql, connection);

        command.Parameters.AddWithValue("@id", customerId);
        command.Parameters.AddWithValue("@name", companyName);

        return command.ExecuteNonQuery();
    }

    public int Update(string customerId, string companyName)
    {
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();

        string sql = """
                     UPDATE customers
                     SET CompanyName = @name
                     WHERE CustomerId = @id
                     """;

        using var command = new MySqlCommand(sql, connection);

        command.Parameters.AddWithValue("@name", companyName);
        command.Parameters.AddWithValue("@id", customerId);

        return command.ExecuteNonQuery();
    }

    public int Delete(string customerId)
    {
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();

        string sql = """
                      DELETE FROM customers
                      WHERE CustomerId = @id
                     """;
        using var command = new MySqlCommand(sql, connection);

        command.Parameters.AddWithValue("@id", customerId);

        return command.ExecuteNonQuery();
    }

    public void ShowOrderWithCustomers()
    {
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();

        string sql = """
                     SELECT orders.OrderID, customers.CompanyName
                     FROM orders
                     JOIN customers ON orders.CustomerID = customers.CustomerID
                     ORDER BY orders.OrderID
                     LIMIT 10
                     """;

        using var command = new MySqlCommand(sql, connection);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            Console.WriteLine(
                $"Замовлення: {reader["OrderID"]} | Компанія: {reader["CompanyName"]}");
        }
    }

    public void ShowCustomersByCountry(string country)
    {
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();

        string sql = """
                     SELECT CustomerID, CompanyName, Country
                     FROM customers
                     WHERE Country = @country
                     ORDER BY CompanyName
                     """;

        using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@country", country);

        using var reader = command.ExecuteReader();

        bool found = false;
        while (reader.Read())
        {
            found = true;
            Console.WriteLine(
                $"{reader["CustomerID"]} | {reader["CompanyName"]} | {reader["Country"]}");
        }

        if (!found)
        {
            Console.WriteLine("Клієнтів у цій країні не знайдено.");
        }
    }

    public void ShowCustomerCountByCountry()
    {
        using var connection = new MySqlConnection(_connectionString);
        connection.Open();

        string sql = """
                     SELECT Country, COUNT(*) AS CustomerCount
                     FROM customers
                     GROUP BY Country
                     ORDER BY Country
                     """;

        using var command = new MySqlCommand(sql, connection);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            string country = reader.IsDBNull(reader.GetOrdinal("Country"))
                ? "Країну не вказано"
                : reader.GetString("Country");

            Console.WriteLine(
                $"{country} — клієнтів: {reader["CustomerCount"]}");
        }
    }
}
