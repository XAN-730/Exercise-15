using System.Collections.Generic;
using System.Threading;
using UTMMRKT.Core.Entities;

namespace UTMMRKT.Core.UseCases;

/// <summary>
/// Defines the use case for identifying products that are about to go out of stock.
/// Adheres to ISP by isolating this specific product query operation.
/// </summary>
public interface ILowStockAlertUseCase
{
    /// <summary>
    /// Executes the use case to retrieve products with stock below or equal to the threshold.
    /// </summary>
    /// <param name="threshold">The stock quantity at or below which a product is considered to have low stock. Must be non-negative.</param>
    /// <param name="ct">Cancellation token for cooperative cancellation.</param>
    /// <returns>An asynchronous sequence of Product domain objects meeting the low-stock criteria. If no products match, the sequence completes without yielding.</returns>
    IAsyncEnumerable<Product> ExecuteAsync(int threshold, CancellationToken ct = default);
}
