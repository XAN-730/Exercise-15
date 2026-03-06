using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UTMMRKT.Core.Entities;

namespace UTMMRKT.Core.UseCases;

/// <summary>
/// Defines the use case for retrieving all sales.
/// Adheres to ISP by isolating this specific sales query operation.
/// </summary>
public interface IFetchAllSalesUseCase
{
    /// <summary>
    /// Executes the use case to retrieve all available sales asynchronously.
    /// </summary>
    /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
    /// <returns>An asynchronous enumerable collection of Sale domain objects.</returns>
    IAsyncEnumerable<Sale> ExecuteAsync(CancellationToken cancellationToken = default);
}
