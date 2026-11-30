# DatabaseLab31

A C# console application for practicing direct database access with ADO.NET and MySqlConnector. It connects to the Northwind MySQL database and demonstrates customer operations and SQL queries.

## Requirements

- .NET 10 SDK
- A running MySQL server with the `northwind` database
- A MySQL account with the required permissions

The project uses MySqlConnector 3.0.0; `dotnet restore` downloads the package.

## Setup and run

1. Ensure the MySQL server is running and the Northwind database is available.
2. If necessary, update the server, port, user, and database settings in `Program.cs`. The current defaults are `localhost`, port `3306`, user `root`, and database `northwind`.
3. From the project directory, run:

   ```bash
   dotnet restore
   dotnet run
   ```

4. Enter the MySQL password when prompted. The current console input displays the password as you type, so avoid sharing the console output. Do not commit passwords to the repository.

## Available operations

The application first displays up to five customers, then offers a menu to:

1. Add a customer.
2. Update a customer's company name.
3. Delete a customer.
4. Display up to ten orders with their customer company names using a join.
5. Find customers by country.
6. Count customers by country using an aggregate query.

Customer creation and updates require a customer ID of at most five characters and a company name of at most 40 characters. Customer IDs must be unique. Changes affect the database, so use test records when practicing; a customer referenced by other records may not be deletable.

## Project structure

- `Program.cs` handles console input, the menu, and error messages.
- `CustomerRepository.cs` contains parameterized SQL commands and database access methods.
- `DatabaseLab31.csproj` defines the .NET target and package dependency.

The application uses direct database access rather than an ORM. The aggregate query groups customers by country and displays a separate label when the country is missing.

Repository: https://github.com/emil720a1/DatabaseLab3.1
