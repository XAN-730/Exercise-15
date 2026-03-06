using System.Threading;
using System.Threading.Tasks;
using UTMMRKT.Core.Entities;

namespace UTMMRKT.Core.UseCases;

/// <summary>
/// Defines the use case for retrieving a customer by its email address.
/// Adheres to ISP and SRP for specific customer identification via email.
/// </summary>
public interface IFetchCustomerByEmailUseCase
{
    /// <summary>
    /// Executes the use case to retrieve a specific customer by email asynchronously.
    /// </summary>
    /// <param name="email">The unique email address of the customer.</param>
    /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
    /// <returns>The Customer domain object if found, otherwise null.</returns>
    Task<Customer?> ExecuteAsync(string email, CancellationToken cancellationToken = default);
}
