using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UTMMRKT.Core.Entities;

namespace UTMMRKT.Core.Repositories;

/// <summary>
/// Defines the persistence contract for the Customer domain entity.
/// Follows Clean Architecture principles and is optimized for .NET 10 Native AOT.
/// </summary>
public interface ICustomerRepository
{
    /// <summary>
    /// Retrieves all customers using asynchronous streaming.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>An asynchronous sequence of customers.</returns>
    IAsyncEnumerable<Customer> GetAllAsync(CancellationToken ct = default);

    /// <summary>
    /// Retrieves a customer by their unique identifier.
    /// </summary>
    /// <param name="id">Unique ID of the customer.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The customer if found, otherwise null.</returns>
    Task<Customer?> GetByIdAsync(int id, CancellationToken ct = default);

    /// <summary>
    /// Retrieves a customer by their email address.
    /// </summary>
    /// <param name="email">Email address of the customer.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The customer if found, otherwise null.</returns>
    Task<Customer?> GetByEmailAsync(string email, CancellationToken ct = default);

    /// <summary>
    /// Persists a new customer in the system.
    /// </summary>
    /// <param name="customer">The domain entity to be added.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The customer entity with its newly assigned unique ID.</returns>
    Task<Customer> AddAsync(Customer customer, CancellationToken ct = default);
}
