using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using UTMMRKT.Core.Entities;
using UTMMRKT.Core.Repositories;
using UTMMRKT.Infrastructure.Mappers;
using UTMMRKT.Infrastructure.Models.Data;

namespace UTMMRKT.Infrastructure.Repositories;

/// <summary>
/// Implementación concreta de ISaleRepository, optimizada para Native AOT.
/// Utiliza constructores primarios, mapeo manual con SqlDataReader y IAsyncEnumerable,
/// evitando problemas N+1 con JOINs optimizados.
/// </summary>
public class SaleRepositoryImpl(IDbConnectionFactory dbConnectionFactory) : ISaleRepository
{
    private const string BaseQuery = @"
        SELECT 
            V.VentaID, V.ClienteID, V.Folio, V.FechaVenta, V.Estatus, V.TotalArticulos, V.TotalVenta,
            C.NombreCompleto AS CustomerName, C.Email AS CustomerEmail, C.EsActivo AS CustomerIsActive,
            DV.DetalleID, DV.ProductoID, DV.PrecioUnitario, DV.Cantidad,
            P.Nombre AS ProductName, P.SKU AS ProductSKU, P.Marca AS ProductBrand, P.Precio AS ProductPrice, P.Stock AS ProductStock
        FROM dbo.Venta AS V
        LEFT JOIN dbo.Cliente AS C ON V.ClienteID = C.ClienteID
        LEFT JOIN dbo.DetalleVenta AS DV ON V.VentaID = DV.VentaID
        LEFT JOIN dbo.Producto AS P ON DV.ProductoID = P.ProductoID";

    public async IAsyncEnumerable<Sale> GetAllAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = dbConnectionFactory.CreateConnection();
        await ((DbConnection)connection).OpenAsync(cancellationToken);

        using var command = new SqlCommand(BaseQuery, (SqlConnection)connection);
        using var reader = await command.ExecuteReaderAsync(cancellationToken);

        await foreach (var sale in ReadSalesFromReaderAsync(reader, cancellationToken))
        {
            yield return sale;
        }
    }

    public async Task<Sale?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        using var connection = dbConnectionFactory.CreateConnection();
        await ((DbConnection)connection).OpenAsync(cancellationToken);

        var query = $"{BaseQuery} WHERE V.VentaID = @Id";
        using var command = new SqlCommand(query, (SqlConnection)connection);
        command.Parameters.AddWithValue("@Id", id);

        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        
        await foreach (var sale in ReadSalesFromReaderAsync(reader, cancellationToken))
        {
            return sale; // Should only be one sale for GetById
        }
        return null;
    }

    public async IAsyncEnumerable<Sale> FindAsync(SaleFilter filter, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = dbConnectionFactory.CreateConnection();
        await ((DbConnection)connection).OpenAsync(cancellationToken);

        var sqlBuilder = new StringBuilder(BaseQuery);
        var command = new SqlCommand();
        var whereAdded = false;

        void AddWhereClause(string clause)
        {
            if (!whereAdded)
            {
                sqlBuilder.Append(" WHERE ");
                whereAdded = true;
            }
            else
            {
                sqlBuilder.Append(" AND ");
            }
            sqlBuilder.Append(clause);
        }

        if (!string.IsNullOrWhiteSpace(filter.Folio))
        {
            AddWhereClause("V.Folio LIKE @Folio");
            command.Parameters.AddWithValue("@Folio", $"%{filter.Folio}%");
        }
        if (filter.ClienteID.HasValue)
        {
            AddWhereClause("V.ClienteID = @ClienteID");
            command.Parameters.AddWithValue("@ClienteID", filter.ClienteID.Value);
        }
        if (filter.StartDate.HasValue)
        {
            AddWhereClause("V.FechaVenta >= @StartDate");
            command.Parameters.AddWithValue("@StartDate", filter.StartDate.Value);
        }
        if (filter.EndDate.HasValue)
        {
            AddWhereClause("V.FechaVenta <= @EndDate");
            command.Parameters.AddWithValue("@EndDate", filter.EndDate.Value);
        }
        if (filter.Status.HasValue)
        {
            AddWhereClause("V.Estatus = @Status");
            command.Parameters.AddWithValue("@Status", (byte)(filter.Status.Value + 1));
        }
        if (filter.MinTotal.HasValue)
        {
            AddWhereClause("V.TotalVenta >= @MinTotal");
            command.Parameters.AddWithValue("@MinTotal", filter.MinTotal.Value);
        }
        if (filter.MaxTotal.HasValue)
        {
            AddWhereClause("V.TotalVenta <= @MaxTotal");
            command.Parameters.AddWithValue("@MaxTotal", filter.MaxTotal.Value);
        }

        command.CommandText = sqlBuilder.ToString();
        command.Connection = (SqlConnection)connection;

        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        await foreach (var sale in ReadSalesFromReaderAsync(reader, cancellationToken))
        {
            yield return sale;
        }
    }

    public async Task<Sale> AddAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        using var connection = dbConnectionFactory.CreateConnection();
        await ((DbConnection)connection).OpenAsync(cancellationToken);
        
        // Start transaction
        using var transaction = connection.BeginTransaction();
        var sqlConnection = (SqlConnection)connection;

        try
        {
            // 1. Validate Stock first and update it
            foreach (var detail in sale.Details)
            {
                const string checkStockSql = "SELECT Stock FROM dbo.Producto WHERE ProductoID = @Id;";
                using var checkStockCmd = new SqlCommand(checkStockSql, sqlConnection, (SqlTransaction)transaction);
                checkStockCmd.Parameters.AddWithValue("@Id", detail.Product.ProductID);
                var currentStock = (int?)await checkStockCmd.ExecuteScalarAsync(cancellationToken);
                
                if (currentStock == null)
                    throw new InvalidOperationException($"Product with ID {detail.Product.ProductID} not found.");
                
                if (currentStock < detail.Quantity)
                    throw new InvalidOperationException($"Insufficient stock for product '{detail.Product.Name}'. Current: {currentStock}, Requested: {detail.Quantity}");

                // Update stock
                const string updateStockSql = "UPDATE dbo.Producto SET Stock = Stock - @Qty WHERE ProductoID = @Id;";
                using var updateStockCmd = new SqlCommand(updateStockSql, sqlConnection, (SqlTransaction)transaction);
                updateStockCmd.Parameters.AddWithValue("@Id", detail.Product.ProductID);
                updateStockCmd.Parameters.AddWithValue("@Qty", detail.Quantity);
                await updateStockCmd.ExecuteNonQueryAsync(cancellationToken);
            }

            // 2. Insert Venta
            var ventaEntity = sale.ToEntity();
            const string insertVentaSql = @"
                INSERT INTO dbo.Venta (Folio, ClienteID, FechaVenta, Estatus, TotalArticulos, TotalVenta) 
                OUTPUT INSERTED.VentaID 
                VALUES (@Folio, @ClienteID, @FechaVenta, @Estatus, @TotalArticulos, @TotalVenta);";
            using var insertVentaCommand = new SqlCommand(insertVentaSql, sqlConnection, (SqlTransaction)transaction);
            
            insertVentaCommand.Parameters.AddWithValue("@Folio", ventaEntity.Folio);
            insertVentaCommand.Parameters.AddWithValue("@ClienteID", (object?)sale.ClienteID ?? DBNull.Value);
            insertVentaCommand.Parameters.AddWithValue("@FechaVenta", ventaEntity.FechaVenta);
            insertVentaCommand.Parameters.AddWithValue("@Estatus", ventaEntity.Estatus);
            insertVentaCommand.Parameters.AddWithValue("@TotalArticulos", ventaEntity.TotalArticulos);
            insertVentaCommand.Parameters.AddWithValue("@TotalVenta", ventaEntity.TotalVenta);

            var newVentaId = (int)await insertVentaCommand.ExecuteScalarAsync(cancellationToken);
            
            // Re-create sale with generated ID
            var createdSale = new Sale(newVentaId, sale.Folio)
            {
                ClienteID = sale.ClienteID,
                SaleDate = sale.SaleDate,
                Status = sale.Status,
                Details = sale.Details
            };

            // 3. Insert DetalleVenta
            const string insertDetalleVentaSql = "INSERT INTO dbo.DetalleVenta (VentaID, ProductoID, PrecioUnitario, Cantidad) VALUES (@VentaID, @ProductoID, @PrecioUnitario, @Cantidad);";
            foreach (var detail in sale.Details)
            {
                var detalleEntity = detail.ToEntity(newVentaId);
                using var insertDetalleVentaCommand = new SqlCommand(insertDetalleVentaSql, sqlConnection, (SqlTransaction)transaction);
                insertDetalleVentaCommand.Parameters.AddWithValue("@VentaID", newVentaId);
                insertDetalleVentaCommand.Parameters.AddWithValue("@ProductoID", detail.Product.ProductID);
                insertDetalleVentaCommand.Parameters.AddWithValue("@PrecioUnitario", detail.UnitPrice);
                insertDetalleVentaCommand.Parameters.AddWithValue("@Cantidad", detail.Quantity);
                await insertDetalleVentaCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            transaction.Commit();
            return createdSale;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public async Task UpdateAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        using var connection = dbConnectionFactory.CreateConnection();
        await ((DbConnection)connection).OpenAsync(cancellationToken);
        
        using var transaction = connection.BeginTransaction();
        var sqlConnection = (SqlConnection)connection;

        try
        {
            // Update Venta
            var ventaEntity = sale.ToEntity();
            const string updateVentaSql = "UPDATE dbo.Venta SET Folio = @Folio, ClienteID = @ClienteID, FechaVenta = @FechaVenta, Estatus = @Estatus, TotalArticulos = @TotalArticulos, TotalVenta = @TotalVenta WHERE VentaID = @VentaID;";
            using var updateVentaCommand = new SqlCommand(updateVentaSql, sqlConnection, (SqlTransaction)transaction);
            
            updateVentaCommand.Parameters.AddWithValue("@VentaID", ventaEntity.VentaID);
            updateVentaCommand.Parameters.AddWithValue("@Folio", ventaEntity.Folio);
            updateVentaCommand.Parameters.AddWithValue("@ClienteID", (object?)sale.ClienteID ?? DBNull.Value);
            updateVentaCommand.Parameters.AddWithValue("@FechaVenta", ventaEntity.FechaVenta);
            updateVentaCommand.Parameters.AddWithValue("@Estatus", ventaEntity.Estatus);
            updateVentaCommand.Parameters.AddWithValue("@TotalArticulos", ventaEntity.TotalArticulos);
            updateVentaCommand.Parameters.AddWithValue("@TotalVenta", ventaEntity.TotalVenta);
            
            await updateVentaCommand.ExecuteNonQueryAsync(cancellationToken);

            // Delete existing DetalleVenta
            const string deleteDetalleVentaSql = "DELETE FROM dbo.DetalleVenta WHERE VentaID = @VentaID;";
            using var deleteDetalleVentaCommand = new SqlCommand(deleteDetalleVentaSql, sqlConnection, (SqlTransaction)transaction);
            deleteDetalleVentaCommand.Parameters.AddWithValue("@VentaID", sale.SaleID);
            await deleteDetalleVentaCommand.ExecuteNonQueryAsync(cancellationToken);

            // Insert new DetalleVenta
            const string insertDetalleVentaSql = "INSERT INTO dbo.DetalleVenta (VentaID, ProductoID, PrecioUnitario, Cantidad) VALUES (@VentaID, @ProductoID, @PrecioUnitario, @Cantidad);";
            foreach (var detail in sale.Details)
            {
                var detalleEntity = detail.ToEntity(sale.SaleID);
                using var insertDetalleVentaCommand = new SqlCommand(insertDetalleVentaSql, sqlConnection, (SqlTransaction)transaction);
                insertDetalleVentaCommand.Parameters.AddWithValue("@VentaID", detalleEntity.VentaID);
                insertDetalleVentaCommand.Parameters.AddWithValue("@ProductoID", detalleEntity.ProductoID);
                insertDetalleVentaCommand.Parameters.AddWithValue("@PrecioUnitario", detalleEntity.PrecioUnitario);
                insertDetalleVentaCommand.Parameters.AddWithValue("@Cantidad", detalleEntity.Cantidad);
                await insertDetalleVentaCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public async Task CancelAsync(int id, CancellationToken cancellationToken = default)
    {
        using var connection = dbConnectionFactory.CreateConnection();
        await ((DbConnection)connection).OpenAsync(cancellationToken);

        const string sql = "UPDATE dbo.Venta SET Estatus = @Estatus WHERE VentaID = @Id;";
        using var command = new SqlCommand(sql, (SqlConnection)connection);
        
        command.Parameters.AddWithValue("@Id", id);
        command.Parameters.AddWithValue("@Estatus", (byte)(SaleStatus.Cancelled + 1)); // Assuming Cancelled is 3 in DB
        
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private async IAsyncEnumerable<Sale> ReadSalesFromReaderAsync(
        SqlDataReader reader, 
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var salesMap = new Dictionary<int, Sale>();
        var productsMap = new Dictionary<int, Product>();

        while (await reader.ReadAsync(cancellationToken))
        {
            var ventaId = reader.GetInt32(reader.GetOrdinal("VentaID"));

            if (!salesMap.TryGetValue(ventaId, out var sale))
            {
                var ventaEntity = new VentaEntity(
                    ventaID: ventaId,
                    folio: reader.GetString(reader.GetOrdinal("Folio"))
                )
                {
                    FechaVenta = reader.GetDateTime(reader.GetOrdinal("FechaVenta")),
                    Estatus = reader.GetByte(reader.GetOrdinal("Estatus")),
                    TotalArticulos = reader.GetInt32(reader.GetOrdinal("TotalArticulos")),
                    TotalVenta = reader.GetDecimal(reader.GetOrdinal("TotalVenta")),
                    ClienteID = reader.IsDBNull(reader.GetOrdinal("ClienteID")) ? null : reader.GetInt32(reader.GetOrdinal("ClienteID"))
                };
                sale = new Sale(ventaEntity.VentaID, ventaEntity.Folio)
                {
                    ClienteID = ventaEntity.ClienteID,
                    SaleDate = ventaEntity.FechaVenta,
                    Status = (SaleStatus)(ventaEntity.Estatus - 1)
                };

                // Populate Customer if ClienteID exists
                if (sale.ClienteID.HasValue && !reader.IsDBNull(reader.GetOrdinal("CustomerName")))
                {
                    sale.Customer = new Customer(
                        customerID: sale.ClienteID.Value,
                        fullName: reader.GetString(reader.GetOrdinal("CustomerName")),
                        email: reader.GetString(reader.GetOrdinal("CustomerEmail")),
                        isActive: reader.GetBoolean(reader.GetOrdinal("CustomerIsActive"))
                    );
                }

                salesMap.Add(ventaId, sale);
            }

            // Check if there are sale details (LEFT JOIN will have nulls for empty sales)
            if (!reader.IsDBNull(reader.GetOrdinal("DetalleID")))
            {
                var productId = reader.GetInt32(reader.GetOrdinal("ProductoID"));
                if (!productsMap.TryGetValue(productId, out var product))
                {
                    var productEntity = new ProductoEntity(
                        productoID: productId,
                        sku: reader.GetString(reader.GetOrdinal("ProductSKU"))
                    )
                    {
                        Nombre = reader.GetString(reader.GetOrdinal("ProductName")),
                        Marca = reader.IsDBNull(reader.GetOrdinal("ProductBrand")) ? null : reader.GetString(reader.GetOrdinal("ProductBrand")),
                        Precio = reader.GetDecimal(reader.GetOrdinal("ProductPrice")),
                        Stock = reader.GetInt32(reader.GetOrdinal("ProductStock"))
                    };
                    product = productEntity.ToDomain();
                    productsMap.Add(productId, product);
                }

                var detalleEntity = new DetalleVentaEntity(
                    detalleID: reader.GetInt32(reader.GetOrdinal("DetalleID")),
                    ventaID: ventaId,
                    productoID: productId
                )
                {
                    PrecioUnitario = reader.GetDecimal(reader.GetOrdinal("PrecioUnitario")),
                    Cantidad = reader.GetInt32(reader.GetOrdinal("Cantidad"))
                };
                sale.Details.Add(detalleEntity.ToDomain(product));
            }
        }

        foreach (var sale in salesMap.Values)
        {
            yield return sale;
        }
    }
}
