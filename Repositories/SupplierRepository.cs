using System.Collections.Generic;
using System.Threading.Tasks;
using MormorDagnysBageri.Data;
using MormorDagnysBageri.Models;
using Npgsql;

namespace MormorDagnysBageri.Repositories;

public class SupplierRepository : ISupplierRepository
{
    public async Task<List<Supplier>> GetAllAsync()
    {
        var suppliers = new List<Supplier>();

        await using var connection = DatabaseConnection.CreateConnection();
        await connection.OpenAsync();

        const string sql = """
            SELECT supplierid, name, address, contactperson, phone, email
            FROM supplier
            ORDER BY name;
            """;

        await using var command = new NpgsqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            suppliers.Add(new Supplier
            {
                SupplierID = reader.GetInt32(0),
                Name = reader.GetString(1),
                Address = reader.GetString(2),
                ContactPerson = reader.GetString(3),
                Phone = reader.GetString(4),
                Email = reader.GetString(5)
            });
        }

        return suppliers;
    }

    public async Task AddAsync(Supplier supplier)
    {
        await using var connection = DatabaseConnection.CreateConnection();
        await connection.OpenAsync();

        const string sql = """
            INSERT INTO supplier (name, address, contactperson, phone, email)
            VALUES (@name, @address, @contactperson, @phone, @email);
            """;

        await using var command = new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("name", supplier.Name);
        command.Parameters.AddWithValue("address", supplier.Address);
        command.Parameters.AddWithValue("contactperson", supplier.ContactPerson);
        command.Parameters.AddWithValue("phone", supplier.Phone);
        command.Parameters.AddWithValue("email", supplier.Email);

        await command.ExecuteNonQueryAsync();
    }

    public async Task DeleteAsync(int supplierId)
    {
        await using var connection = DatabaseConnection.CreateConnection();
        await connection.OpenAsync();

        const string sql = """
            DELETE FROM supplier
            WHERE supplierid = @supplierId;
            """;

        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("supplierId", supplierId);

        await command.ExecuteNonQueryAsync();
    }
}