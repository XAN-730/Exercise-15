using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UTMMRKT.Core.Entities;

namespace UTMMRKT.Core.Repositories;

/// <summary>
/// Criteria for filtering sales in the repository.
/// Optimized with C# 14 primary constructors and immutable record properties.
/// </summary>
public record SaleFilter(
    string? Folio = null,
    int? ClienteID = null,
    DateTime? StartDate = null,
    DateTime? EndDate = null,
    SaleStatus? Status = null,
    decimal? MinTotal = null,
    decimal? MaxTotal = null
);

/// <summary>
/// Defines the persistence contract for the Sale aggregate root.
/// Adheres to Clean Architecture principles and optimized for .NET 10 Native AOT.
/// </summary>
public interface ISaleRepository
{
    /// <summary>
    /// Retrieves all sales as an asynchronous stream.
    /// Uses IAsyncEnumerable to optimize memory usage during processing.
    /// </summary>
    /// <param name="cancellationToken">Token for cooperative cancellation.</param>
    /// <returns>An asynchronous stream of Sale domain objects.</returns>
    IAsyncEnumerable<Sale> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a specific sale by its unique identifier, including its details.
    /// </summary>
    /// <param name="id">The unique identifier of the sale.</param>
    /// <param name="cancellationToken">Token for cooperative cancellation.</param>
    /// <returns>The Sale aggregate if found; otherwise, null.</returns>
    Task<Sale?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Searches for sales that match the specified criteria.
    /// </summary>
    /// <param name="filter">The filtering criteria.</param>
    /// <param name="cancellationToken">Token for cooperative cancellation.</param>
    /// <returns>An asynchronous stream of matching Sale domain objects.</returns>
    IAsyncEnumerable<Sale> FindAsync(SaleFilter filter, CancellationToken cancellationToken = default);

    /// <summary>
    /// Persists a new sale aggregate in the system.
    /// </summary>
    /// <param name="sale">The sale domain object to persist.</param>
    /// <param name="cancellationToken">Token for cooperative cancellation.</param>
    /// <returns>The persisted sale object with its generated identity.</returns>
    Task<Sale> AddAsync(Sale sale, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing sale aggregate and its associated details.
    /// </summary>
    /// <param name="sale">The sale domain object with updated values.</param>
    /// <param name="cancellationToken">Token for cooperative cancellation.</param>
    Task UpdateAsync(Sale sale, CancellationToken cancellationToken = default);

    /// <summary>
    /// Cancels a sale by updating its status.
    /// </summary>
    /// <param name="id">The unique identifier of the sale.</param>
    /// <param name="cancellationToken">Token for cooperative cancellation.</param>
    Task CancelAsync(int id, CancellationToken cancellationToken = default);
}
