using System.Threading;
using System.Threading.Tasks;
using UTMMRKT.Core.Entities;

namespace UTMMRKT.Core.UseCases;

/// <summary>
/// Defines the use case for creating a new sale.
/// Adheres to ISP by isolating this specific sale creation operation.
/// </summary>
public interface ICreateSaleUseCase
{
    /// <summary>
    /// Executes the use case to create a new sale asynchronously.
    /// </summary>
    /// <param name="sale">The sale domain object to create. SaleID should be 0 for new sales.</param>
    /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
    /// <returns>A Task that represents the asynchronous operation, containing the created Sale domain object with its generated ID.</returns>
    Task<Sale> ExecuteAsync(Sale sale, CancellationToken cancellationToken = default);
}
