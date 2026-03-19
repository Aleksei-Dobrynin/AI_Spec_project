using Npgsql;

var cs = "Host=localhost;Port=5432;Database=archcrm;Username=postgres;Password=4697";
var sqlPath = Path.GetFullPath(Path.Combine("docs", "specs", "DB_Migration", "archCRM_migration_0004.sql"));

if (!File.Exists(sqlPath))
{
    Console.WriteLine($"File not found: {sqlPath}");
    return 1;
}

var sql = File.ReadAllText(sqlPath);
Console.WriteLine($"Migration file: {sqlPath} ({sql.Length} chars)");

try
{
    using var conn = new NpgsqlConnection(cs);
    conn.Open();
    Console.WriteLine("Connected to PostgreSQL OK");

    using var cmd = new NpgsqlCommand(sql, conn);
    cmd.ExecuteNonQuery();
    Console.WriteLine("Migration 0004 executed successfully!");
    return 0;
}
catch (Exception ex)
{
    Console.WriteLine($"ERROR: {ex.Message}");
    if (ex.InnerException != null)
        Console.WriteLine($"Inner: {ex.InnerException.Message}");
    return 1;
}
