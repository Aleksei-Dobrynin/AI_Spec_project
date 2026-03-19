using System.Data;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace ArchiCRM.Infrastructure.Persistence;

public interface IDapperContext
{
    IDbConnection CreateConnection();
}

public class DapperContext : IDapperContext
{
    private readonly string _connectionString;

    public DapperContext(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException("Connection string 'Default' not found");
    }

    public IDbConnection CreateConnection() => new NpgsqlConnection(_connectionString);
}
