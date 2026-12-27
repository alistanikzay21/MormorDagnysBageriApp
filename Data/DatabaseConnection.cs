using Npgsql;
using System.Text.Json;
using System.IO;

namespace MormorDagnysBageri.Data;

public static class DatabaseConnection
{
    public static NpgsqlConnection CreateConnection()
    {
        string json = File.ReadAllText("appsettings.json");

        using JsonDocument document = JsonDocument.Parse(json);

        string connectionString = document.RootElement
            .GetProperty("ConnectionStrings")
            .GetProperty("DefaultConnection")
            .GetString()!;

        return new NpgsqlConnection(connectionString);
    }
}