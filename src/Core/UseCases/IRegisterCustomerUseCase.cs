using System.Threading;
using System.Threading.Tasks;
using UTMMRKT.Core.Entities;

namespace UTMMRKT.Core.UseCases;

/// <summary>
/// Defines the use case for registering a new customer in the system.
/// Adheres to ISP and SRP for customer registration.
/// </summary>
public interface IRegisterCustomerUseCase
{
    /// <summary>
    /// Executes the use case to register a new customer asynchronously.
    /// </summary>
    /// <param name="customer">The customer domain object containing registration details.</param>
    /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
    /// <returns>The newly registered customer domain object with its unique identifier assigned.</returns>
    Task<Customer> ExecuteAsync(Customer customer, CancellationToken cancellationToken = default);
}
