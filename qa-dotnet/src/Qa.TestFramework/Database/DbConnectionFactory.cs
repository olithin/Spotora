using Microsoft.Extensions.Options;
using Npgsql;
using Qa.TestFramework.Config;

namespace Qa.TestFramework.Database;

/// <summary>Opens <see cref="Npgsql.NpgsqlConnection"/> instances for read-only QA verification queries.</summary>
public sealed class DbConnectionFactory
{
    private readonly string _connectionString;

    public DbConnectionFactory(IOptions<DatabaseOptions> options)
    {
        _connectionString = options.Value.ConnectionString
            ?? throw new InvalidOperationException(
                "Database connection string missing. Set Database:ConnectionString or ConnectionStrings:DefaultConnection (bound in DI).");
    }

    public NpgsqlConnection CreateConnection() => new(_connectionString);
}
