using System.Threading;
using System.Threading.Tasks;
using UTMMRKT.Core.Entities;

namespace UTMMRKT.Core.UseCases;

/// <summary>
/// Defines the use case for retrieving a specific sale by its unique identifier.
/// Adheres to ISP by isolating this specific sales query operation.
/// </summary>
public interface IFetchSaleByIdUseCase
{
    /// <summary>
    /// Executes the use case to retrieve a sale by its ID asynchronously.
    /// </summary>
    /// <param name="id">The unique identifier of the sale.</param>
    /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
    /// <returns>A Task that represents the asynchronous operation, containing the Sale domain object if found, otherwise null.</returns>
    Task<Sale?> ExecuteAsync(int id, CancellationToken cancellationToken = default);
}
