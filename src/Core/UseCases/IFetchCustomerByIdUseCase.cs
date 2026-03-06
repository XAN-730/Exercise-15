using System.Threading;
using System.Threading.Tasks;
using UTMMRKT.Core.Entities;

namespace UTMMRKT.Core.UseCases;

/// <summary>
/// Defines the use case for retrieving a customer by its ID.
/// Adheres to ISP and SRP for specific customer identification.
/// </summary>
public interface IFetchCustomerByIdUseCase
{
    /// <summary>
    /// Executes the use case to retrieve a specific customer by ID asynchronously.
    /// </summary>
    /// <param name="id">The unique identifier of the customer.</param>
    /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
    /// <returns>The Customer domain object if found, otherwise null.</returns>
    Task<Customer?> ExecuteAsync(int id, CancellationToken cancellationToken = default);
}
