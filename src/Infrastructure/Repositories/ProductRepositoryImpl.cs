using System.Collections.Generic;
using System.Data.Common;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using UTMMRKT.Core.Entities;
using UTMMRKT.Core.Repositories;
using UTMMRKT.Infrastructure.Mappers;
using UTMMRKT.Infrastructure.Models.Data;

using System.Runtime.CompilerServices;

namespace UTMMRKT.Infrastructure.Repositories;

/// <summary>
/// Implementación concreta de IProductRepository, optimizada para Native AOT.
/// Utiliza constructores primarios, mapeo manual con SqlDataReader y IAsyncEnumerable.
/// </summary>
public class ProductRepositoryImpl(IDbConnectionFactory dbConnectionFactory) : IProductRepository
{
    public async IAsyncEnumerable<Product> GetAllAsync([EnumeratorCancellation] CancellationToken ct = default)
    {
        using var connection = dbConnectionFactory.CreateConnection();
        await ((DbConnection)connection).OpenAsync(ct);

        using var command = new SqlCommand("SELECT ProductoID, SKU, Nombre, Marca, Precio, Stock FROM dbo.Producto;", (SqlConnection)connection);
        
        using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            var entity = new ProductoEntity(
                productoID: reader.GetInt32(0),
                sku: reader.GetString(1)
            )
            {
                Nombre = reader.GetString(2),
                Marca = reader.IsDBNull(3) ? null : reader.GetString(3),
                Precio = reader.GetDecimal(4),
                Stock = reader.GetInt32(5)
            };
            yield return entity.ToDomain();
        }
    }

    public async Task<Product?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        using var connection = dbConnectionFactory.CreateConnection();
        await ((DbConnection)connection).OpenAsync(ct);

        using var command = new SqlCommand("SELECT ProductoID, SKU, Nombre, Marca, Precio, Stock FROM dbo.Producto WHERE ProductoID = @Id;", (SqlConnection)connection);
        command.Parameters.AddWithValue("@Id", id);

        using var reader = await command.ExecuteReaderAsync(ct);
        if (await reader.ReadAsync(ct))
        {
            var entity = new ProductoEntity(
                productoID: reader.GetInt32(0),
                sku: reader.GetString(1)
            )
            {
                Nombre = reader.GetString(2),
                Marca = reader.IsDBNull(3) ? null : reader.GetString(3),
                Precio = reader.GetDecimal(4),
                Stock = reader.GetInt32(5)
            };
            return entity.ToDomain();
        }

        return null;
    }

    public async IAsyncEnumerable<Product> FindAsync(ProductFilter filter, [EnumeratorCancellation] CancellationToken ct = default)
    {
        using var connection = dbConnectionFactory.CreateConnection();
        await ((DbConnection)connection).OpenAsync(ct);

        var sqlBuilder = new StringBuilder("SELECT ProductoID, SKU, Nombre, Marca, Precio, Stock FROM dbo.Producto WHERE 1=1");
        var command = new SqlCommand();

        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            sqlBuilder.Append(" AND Nombre LIKE @Name");
            command.Parameters.AddWithValue("@Name", $"%{filter.Name}%");
        }
        if (!string.IsNullOrWhiteSpace(filter.SKU))
        {
            sqlBuilder.Append(" AND SKU = @SKU");
            command.Parameters.AddWithValue("@SKU", filter.SKU);
        }
        if (!string.IsNullOrWhiteSpace(filter.Brand))
        {
            sqlBuilder.Append(" AND Marca = @Brand");
            command.Parameters.AddWithValue("@Brand", filter.Brand);
        }
        if (filter.MinPrice.HasValue)
        {
            sqlBuilder.Append(" AND Precio >= @MinPrice");
            command.Parameters.AddWithValue("@MinPrice", filter.MinPrice.Value);
        }
        if (filter.MaxPrice.HasValue)
        {
            sqlBuilder.Append(" AND Precio <= @MaxPrice");
            command.Parameters.AddWithValue("@MaxPrice", filter.MaxPrice.Value);
        }
        
        command.CommandText = sqlBuilder.ToString();
        command.Connection = (SqlConnection)connection;

        using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            var entity = new ProductoEntity(
                productoID: reader.GetInt32(0),
                sku: reader.GetString(1)
            )
            {
                Nombre = reader.GetString(2),
                Marca = reader.IsDBNull(3) ? null : reader.GetString(3),
                Precio = reader.GetDecimal(4),
                Stock = reader.GetInt32(5)
            };
            yield return entity.ToDomain();
        }
    }
    
    public async Task<int> AddAsync(Product product, CancellationToken ct = default)
    {
        using var connection = dbConnectionFactory.CreateConnection();
        await ((DbConnection)connection).OpenAsync(ct);

        var entity = product.ToEntity();
        
        const string sql = "INSERT INTO dbo.Producto (SKU, Nombre, Marca, Precio, Stock) OUTPUT INSERTED.ProductoID VALUES (@SKU, @Nombre, @Marca, @Precio, @Stock);";
        using var command = new SqlCommand(sql, (SqlConnection)connection);
        
        command.Parameters.AddWithValue("@SKU", entity.SKU);
        command.Parameters.AddWithValue("@Nombre", entity.Nombre);
        command.Parameters.AddWithValue("@Marca", (object?)entity.Marca ?? DBNull.Value);
        command.Parameters.AddWithValue("@Precio", entity.Precio);
        command.Parameters.AddWithValue("@Stock", entity.Stock);

        var newId = await command.ExecuteScalarAsync(ct);
        return (int)newId!;
    }

    public async Task UpdateAsync(Product product, CancellationToken ct = default)
    {
        using var connection = dbConnectionFactory.CreateConnection();
        await ((DbConnection)connection).OpenAsync(ct);
        
        var entity = product.ToEntity();

        const string sql = "UPDATE dbo.Producto SET SKU = @SKU, Nombre = @Nombre, Marca = @Marca, Precio = @Precio, Stock = @Stock WHERE ProductoID = @ProductoID;";
        using var command = new SqlCommand(sql, (SqlConnection)connection);
        
        command.Parameters.AddWithValue("@ProductoID", entity.ProductoID);
        command.Parameters.AddWithValue("@SKU", entity.SKU);
        command.Parameters.AddWithValue("@Nombre", entity.Nombre);
        command.Parameters.AddWithValue("@Marca", (object?)entity.Marca ?? DBNull.Value);
        command.Parameters.AddWithValue("@Precio", entity.Precio);
        command.Parameters.AddWithValue("@Stock", entity.Stock);
        
        await command.ExecuteNonQueryAsync(ct);
    }
    
    public async Task UpdateStockAsync(int id, int newStock, CancellationToken ct = default)
    {
        using var connection = dbConnectionFactory.CreateConnection();
        await ((DbConnection)connection).OpenAsync(ct);
        
        const string sql = "UPDATE dbo.Producto SET Stock = @Stock WHERE ProductoID = @Id;";
        using var command = new SqlCommand(sql, (SqlConnection)connection);
        
        command.Parameters.AddWithValue("@Id", id);
        command.Parameters.AddWithValue("@Stock", newStock);
        
        await command.ExecuteNonQueryAsync(ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        using var connection = dbConnectionFactory.CreateConnection();
        await ((DbConnection)connection).OpenAsync(ct);
        
        const string sql = "DELETE FROM dbo.Producto WHERE ProductoID = @Id;";
        using var command = new SqlCommand(sql, (SqlConnection)connection);
        
        command.Parameters.AddWithValue("@Id", id);

        await command.ExecuteNonQueryAsync(ct);
    }
}
