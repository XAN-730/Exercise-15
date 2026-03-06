using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UTMMRKT.Core.Entities;
using UTMMRKT.Core.Repositories; // SaleFilter is defined here

namespace UTMMRKT.Core.UseCases;

/// <summary>
/// Defines the use case for finding sales based on specified filter criteria.
/// Adheres to ISP by isolating this specific sales query operation.
/// </summary>
public interface IFetchSalesByFilterUseCase
{
    /// <summary>
    /// Executes the use case to find sales matching the filter criteria asynchronously.
    /// </summary>
    /// <param name="filter">The filter criteria for sales.</param>
    /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
    /// <returns>An asynchronous enumerable collection of Sale domain objects that match the filter.</returns>
    IAsyncEnumerable<Sale> ExecuteAsync(SaleFilter filter, CancellationToken cancellationToken = default);
}
