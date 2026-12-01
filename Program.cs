using DatabaseLab31;
using MySqlConnector;

Console.WriteLine("Введи пароль MySQL: ");
string? password = Console.ReadLine();

var connectionString = new MySqlConnectionStringBuilder
{
    Server = "localhost",
    Port = 3306,
    UserID = "root",
    Password = password,
    Database = "northwind"
};

try
{
    using var connection = new MySqlConnection(connectionString.ConnectionString);

    connection.Open();

    Console.WriteLine("Підключення до бази успішне!");

    string sql = "SELECT CustomerID, CompanyName FROM customers LIMIT 5";

    using var command = new MySqlCommand(sql, connection);
    using var reader = command.ExecuteReader();

    while (reader.Read())
    {
        Console.WriteLine($"{reader["CustomerID"]} — {reader["CompanyName"]}");
    }

    reader.Close();

    while (true)
    {
        Console.WriteLine();
        Console.WriteLine("1. Додати клієнта");
        Console.WriteLine("2. Змінити клієнта");
        Console.WriteLine("3. Видалити клієнта");
        Console.WriteLine("4. Показати замовлення та клієнтів");
        Console.WriteLine("5. Знайти клієнтів за країною");
        Console.WriteLine("6. Показати кількість клієнтів за країнами");
        Console.WriteLine("7. Показати всіх клієнтів");
        Console.WriteLine("0. Вийти");

        Console.Write("Обери дію: ");
        string? choice = Console.ReadLine()?.Trim();

        if (choice is null or "0")
        {
            Console.WriteLine("Роботу завершено.");
            break;
        }

        try
        {

            if (choice == "1")
            {
                Console.Write("Введи ID нового клієнта: ");
                string? customerId = Console.ReadLine()?.Trim();

                Console.Write("Введи назву компанії: ");
                string? companyName = Console.ReadLine()?.Trim();

                if (string.IsNullOrWhiteSpace(customerId) || string.IsNullOrWhiteSpace(companyName))
                {
                    Console.WriteLine("ID та назва компанії не можуть бути порожніми.");
                }
                else if (customerId.Length > 5 || companyName.Length > 40)
                {
                    Console.WriteLine("ID може містити до 5 символів, назва компанії — до 40.");
                }
                else
                {
                    var _repository = new CustomerRepository(connectionString.ConnectionString);

                    int affectedRows = await _repository.CreateAsync(customerId, companyName);

                    Console.WriteLine($"Додано записів: {affectedRows}");
                }
            }
            else if (choice == "2")
            {
                Console.Write("Введи ID клієнта для зміни: ");
                string? updateId = Console.ReadLine()?.Trim();

                Console.Write("Введи нову назву компанії: ");
                string? newName = Console.ReadLine()?.Trim();

                if (string.IsNullOrWhiteSpace(updateId) || string.IsNullOrWhiteSpace(newName))
                {
                    Console.WriteLine("ID та назва компанії не можуть бути порожніми.");
                }
                else if (updateId.Length > 5 || newName.Length > 40)
                {
                    Console.WriteLine("ID може містити до 5 символів, назва компанії — до 40.");
                }
                else
                {
                    var _repository = new CustomerRepository(connectionString.ConnectionString);
                    int updatedRows = await _repository.UpdateAsync(updateId, newName);
                    Console.WriteLine($"Оновлено записів: {updatedRows}");
                }
            }
            else if (choice == "3")
            {
                Console.Write("Введи ID клієнта для видалення: ");
                string? deleteId = Console.ReadLine()?.Trim();

                if (string.IsNullOrWhiteSpace(deleteId))
                {
                    Console.WriteLine("ID клієнта не може бути порожнім.");
                }
                else
                {
                    var _repository = new CustomerRepository(connectionString.ConnectionString);

                    int deletedRows = await _repository.DeleteAsync(deleteId);

                    Console.WriteLine($"Видалено записів: {deletedRows}");
                }
            }
            else if (choice == "4")
            {
                var _repository = new CustomerRepository(connectionString.ConnectionString);

                var orders = await _repository.GetOrdersWithCustomersAsync();

                foreach (var order in orders)
                {
                    Console.WriteLine(
                        $"Замовлення: {order.OrderID} | Компанія: {order.CompanyName}");
                }
            }
            else if (choice == "5")
            {
                Console.Write("Введи країну: ");
                string? country = Console.ReadLine()?.Trim();

                if (string.IsNullOrWhiteSpace(country))
                {
                    Console.WriteLine("Назва країни не може бути порожньою.");
                }
                else
                {
                    var repository = new CustomerRepository(
                        connectionString.ConnectionString
                    );

                    var customers = await repository.GetByCountryAsync(country);

                    foreach (var customer in customers)
                    {
                        Console.WriteLine(
                            $"{customer.CustomerId} | {customer.CompanyName} | {customer.Country}");
                    }
                }
            }
            else if (choice == "6")
            {
                var repository = new CustomerRepository(connectionString.ConnectionString);

                var counts = await repository.GetCustomerCountByCountryAsync();

                foreach (var item in counts)
                {
                    Console.WriteLine(
                        $"{item.Country ?? "Країну не вказано"} — клієнтів: {item.CustomerCount}");
                }

            }
            else if (choice == "7")
            {
                var _repository = new CustomerRepository(connectionString.ConnectionString);

                var customers = await _repository.GetAllAsync();

                foreach (var customer in customers)
                {
                    Console.WriteLine(
                        $"{customer.CustomerId} | {customer.CompanyName} | {customer.Country ?? "Не вказано"}");
                }
            }
            else
            {
                Console.WriteLine("Невідома дія.");
            }
        }
        catch (MySqlException error)
        {
            Console.WriteLine($"Помилка роботи з базою: {error.Message}");
        }
    }
}
catch (MySqlException error)
{
    Console.WriteLine($"Помилка роботи з базою: {error.Message}");
}
