using Npgsql;

namespace Fairway.Infrastructure;

public interface IDatabaseContext
{
    Task<NpgsqlTransaction> BeginTransaction();

    Task<NpgsqlDataReader> ExecuteQuery(
        string sql,
        Dictionary<string, object> parameters,
        NpgsqlTransaction? transaction = null);

    Task<int> ExecuteNonQuery(
        string sql,
        Dictionary<string, object> parameters,
        NpgsqlTransaction? transaction = null);
}

public class DatabaseContext : IDatabaseContext
{
    private readonly string _connectionString;

    public DatabaseContext()
    {
        _connectionString = "Host=localhost;Username=postgres;Password=bonjour;Database=fairway";
    }

    public async Task<NpgsqlTransaction> BeginTransaction()
    {
        var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();

        return await conn.BeginTransactionAsync();
    }

    public async Task<NpgsqlDataReader> ExecuteQuery(
        string sql,
        Dictionary<string, object> parameters,
        NpgsqlTransaction? transaction = null)
    {
        var conn = transaction?.Connection 
                   ?? new NpgsqlConnection(_connectionString);

        if (conn.State != System.Data.ConnectionState.Open)
        {
            await conn.OpenAsync();
        }

        var cmd = new NpgsqlCommand(sql, conn, transaction);

        foreach (var p in parameters)
        {
            cmd.Parameters.AddWithValue(p.Key, p.Value);
        }

        return await cmd.ExecuteReaderAsync(
            transaction == null
                ? System.Data.CommandBehavior.CloseConnection
                : System.Data.CommandBehavior.Default);
    }

    public async Task<int> ExecuteNonQuery(
        string sql,
        Dictionary<string, object> parameters,
        NpgsqlTransaction? transaction = null)
    {
        if (transaction is null)
        {
            await using var conn = new NpgsqlConnection(_connectionString);
            await conn.OpenAsync();

            await using var cmd = new NpgsqlCommand(sql, conn);
            foreach (var p in parameters)
            {
                cmd.Parameters.AddWithValue(p.Key, p.Value);
            }

            return await cmd.ExecuteNonQueryAsync();
        }
        else
        {
            await using var cmd = new NpgsqlCommand(
                sql,
                transaction.Connection!,
                transaction);

            foreach (var p in parameters)
            {
                cmd.Parameters.AddWithValue(p.Key, p.Value);
            }

            return await cmd.ExecuteNonQueryAsync();
        }
    }
}