using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UTMMRKT.Core.Entities;

namespace UTMMRKT.Core.UseCases;

/// <summary>
/// Defines the use case for retrieving all customers.
/// Adheres to ISP and SRP for retrieving customer information.
/// </summary>
public interface IFetchAllCustomersUseCase
{
    /// <summary>
    /// Executes the use case to retrieve all customers asynchronously.
    /// </summary>
    /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
    /// <returns>An asynchronous enumerable collection of Customer domain objects.</returns>
    IAsyncEnumerable<Customer> ExecuteAsync(CancellationToken cancellationToken = default);
}
