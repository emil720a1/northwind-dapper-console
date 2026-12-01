using MySqlConnector;

namespace DatabaseLab31;

public abstract class BaseRepository
{
    private readonly string _connectionString;

    protected BaseRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    protected async Task<MySqlConnection> CreateOpenConnectionAsync()
    {
        var connection = new MySqlConnection(_connectionString);

        try
        {
            await connection.OpenAsync();
            return connection;
        }
        catch (Exception e)
        {
            await connection.DisposeAsync();
            throw;
        }
    }
}