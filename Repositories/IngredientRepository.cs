using System.Collections.Generic;
using System.Threading.Tasks;
using MormorDagnysBageri.Data;
using MormorDagnysBageri.DTOs;
using MormorDagnysBageri.Models;
using Npgsql;

namespace MormorDagnysBageri.Repositories;

public class IngredientRepository : IIngredientRepository
{
    public async Task<List<IngredientDto>> GetAllAsync()
    {
        var ingredients = new List<IngredientDto>();

        await using var connection = DatabaseConnection.CreateConnection();
        await connection.OpenAsync();

        const string sql = """
            SELECT
                i.ingredientid,
                i.name,
                si.supplieringredientid,
                si.supplierid,
                s.name,
                si.articlenumber,
                si.priceperkg
            FROM ingredient i
            LEFT JOIN supplieringredient si
                ON i.ingredientid = si.ingredientid
            LEFT JOIN supplier s
                ON si.supplierid = s.supplierid
            ORDER BY i.name;
            """;

        await using var command = new NpgsqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            ingredients.Add(new IngredientDto
            {
                IngredientID = reader.GetInt32(0),
                Name = reader.GetString(1),
                SupplierIngredientID = reader.IsDBNull(2) ? null : reader.GetInt32(2),
                SupplierID = reader.IsDBNull(3) ? null : reader.GetInt32(3),
                SupplierName = reader.IsDBNull(4) ? null : reader.GetString(4),
                ArticleNumber = reader.IsDBNull(5) ? string.Empty : reader.GetString(5),
                PricePerKg = reader.IsDBNull(6) ? 0 : reader.GetDecimal(6)
            });
        }

        return ingredients;
    }

    public async Task AddAsync(Ingredient ingredient, SupplierIngredient supplierIngredient)
    {
        await using var connection = DatabaseConnection.CreateConnection();
        await connection.OpenAsync();

        await using var transaction = await connection.BeginTransactionAsync();

        const string ingredientSql = """
            INSERT INTO ingredient (name)
            VALUES (@name)
            RETURNING ingredientid;
            """;

        await using var ingredientCommand = new NpgsqlCommand(
            ingredientSql, connection, transaction);

        ingredientCommand.Parameters.AddWithValue("name", ingredient.Name);

        int ingredientId = (int)(await ingredientCommand.ExecuteScalarAsync())!;

        const string supplierIngredientSql = """
            INSERT INTO supplieringredient
                (supplierid, ingredientid, articlenumber, priceperkg)
            VALUES
                (@supplierId, @ingredientId, @articleNumber, @pricePerKg);
            """;

        await using var supplierIngredientCommand = new NpgsqlCommand(
            supplierIngredientSql, connection, transaction);

        supplierIngredientCommand.Parameters.AddWithValue(
            "supplierId", supplierIngredient.SupplierID!.Value);

        supplierIngredientCommand.Parameters.AddWithValue(
            "ingredientId", ingredientId);

        supplierIngredientCommand.Parameters.AddWithValue(
            "articleNumber", supplierIngredient.ArticleNumber);

        supplierIngredientCommand.Parameters.AddWithValue(
            "pricePerKg", supplierIngredient.PricePerKg);

        await supplierIngredientCommand.ExecuteNonQueryAsync();

        await transaction.CommitAsync();
    }

    public async Task UpdatePriceAsync(int supplierIngredientId, decimal newPrice)
    {
        await using var connection = DatabaseConnection.CreateConnection();
        await connection.OpenAsync();

        const string sql = """
            UPDATE supplieringredient
            SET priceperkg = @newPrice
            WHERE supplieringredientid = @supplierIngredientId;
            """;

        await using var command = new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("newPrice", newPrice);
        command.Parameters.AddWithValue("supplierIngredientId", supplierIngredientId);

        await command.ExecuteNonQueryAsync();
    }

    public async Task UpdateSupplierAsync(int supplierIngredientId, int newSupplierId)
    {
        await using var connection = DatabaseConnection.CreateConnection();
        await connection.OpenAsync();

        const string sql = """
            UPDATE supplieringredient
            SET supplierid = @newSupplierId
            WHERE supplieringredientid = @supplierIngredientId;
            """;

        await using var command = new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("newSupplierId", newSupplierId);
        command.Parameters.AddWithValue("supplierIngredientId", supplierIngredientId);

        await command.ExecuteNonQueryAsync();
    }
}