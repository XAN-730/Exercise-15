using System.Collections.Generic;
using System.Data.Common;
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
/// Concrete implementation of ICustomerRepository, optimized for Native AOT.
/// Utilizes primary constructors, manual mapping with SqlDataReader, and IAsyncEnumerable.
/// </summary>
public class CustomerRepositoryImpl(IDbConnectionFactory dbConnectionFactory) : ICustomerRepository
{
    public async IAsyncEnumerable<Customer> GetAllAsync([EnumeratorCancellation] CancellationToken ct = default)
    {
        using var connection = dbConnectionFactory.CreateConnection();
        await ((DbConnection)connection).OpenAsync(ct);

        const string sql = "SELECT ClienteID, NombreCompleto, Email, EsActivo FROM dbo.Cliente;";
        using var command = new SqlCommand(sql, (SqlConnection)connection);
        
        using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            var entity = new CustomerEntity(
                customerId: reader.GetInt32(0),
                fullName: reader.GetString(1),
                email: reader.GetString(2),
                isActive: reader.GetBoolean(3)
            );
            yield return entity.ToDomain();
        }
    }

    public async Task<Customer?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        using var connection = dbConnectionFactory.CreateConnection();
        await ((DbConnection)connection).OpenAsync(ct);

        const string sql = "SELECT ClienteID, NombreCompleto, Email, EsActivo FROM dbo.Cliente WHERE ClienteID = @Id;";
        using var command = new SqlCommand(sql, (SqlConnection)connection);
        command.Parameters.AddWithValue("@Id", id);

        using var reader = await command.ExecuteReaderAsync(ct);
        if (await reader.ReadAsync(ct))
        {
            var entity = new CustomerEntity(
                customerId: reader.GetInt32(0),
                fullName: reader.GetString(1),
                email: reader.GetString(2),
                isActive: reader.GetBoolean(3)
            );
            return entity.ToDomain();
        }

        return null;
    }

    public async Task<Customer?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        using var connection = dbConnectionFactory.CreateConnection();
        await ((DbConnection)connection).OpenAsync(ct);

        const string sql = "SELECT ClienteID, NombreCompleto, Email, EsActivo FROM dbo.Cliente WHERE Email = @Email;";
        using var command = new SqlCommand(sql, (SqlConnection)connection);
        command.Parameters.AddWithValue("@Email", email);

        using var reader = await command.ExecuteReaderAsync(ct);
        if (await reader.ReadAsync(ct))
        {
            var entity = new CustomerEntity(
                customerId: reader.GetInt32(0),
                fullName: reader.GetString(1),
                email: reader.GetString(2),
                isActive: reader.GetBoolean(3)
            );
            return entity.ToDomain();
        }

        return null;
    }

    public async Task<Customer> AddAsync(Customer customer, CancellationToken ct = default)
    {
        using var connection = dbConnectionFactory.CreateConnection();
        await ((DbConnection)connection).OpenAsync(ct);

        var entity = customer.ToEntity();
        
        const string sql = "INSERT INTO dbo.Cliente (NombreCompleto, Email, EsActivo) OUTPUT INSERTED.ClienteID VALUES (@FullName, @Email, @IsActive);";
        using var command = new SqlCommand(sql, (SqlConnection)connection);
        
        command.Parameters.AddWithValue("@FullName", entity.FullName);
        command.Parameters.AddWithValue("@Email", entity.Email);
        command.Parameters.AddWithValue("@IsActive", entity.IsActive);

        var newId = await command.ExecuteScalarAsync(ct);
        
        // Return new customer domain object with the generated ID
        return new Customer(
            customerID: (int)newId!,
            fullName: customer.FullName,
            email: customer.Email,
            isActive: customer.IsActive
        );
    }
}
