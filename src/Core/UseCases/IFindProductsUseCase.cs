using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UTMMRKT.Core.Entities;
using UTMMRKT.Core.Repositories; // ProductFilter is defined here

namespace UTMMRKT.Core.UseCases;

/// <summary>
/// Defines the use case for finding products based on specified filter criteria.
/// Adheres to ISP by isolating this specific product query operation.
/// </summary>
public interface IFindProductsUseCase
{
    /// <summary>
    /// Executes the use case to find products matching the filter criteria asynchronously.
    /// </summary>
    /// <param name="filter">The filter criteria for products.</param>
    /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
    /// <returns>An asynchronous enumerable collection of Product domain objects that match the filter.</returns>
    IAsyncEnumerable<Product> ExecuteAsync(ProductFilter filter, CancellationToken cancellationToken = default);
}
