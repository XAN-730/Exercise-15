using System.Threading;
using System.Threading.Tasks;
using UTMMRKT.Core.Entities; // For SaleStatus enum

namespace UTMMRKT.Core.UseCases;

/// <summary>
/// Defines the use case for updating the status of an existing sale.
/// Adheres to ISP by isolating this specific sale update operation.
/// </summary>
public interface IUpdateSaleStatusUseCase
{
    /// <summary>
    /// Executes the use case to update the status of an existing sale asynchronously.
    /// </summary>
    /// <param name="saleId">The unique identifier of the sale to update.</param>
    /// <param name="newStatus">The new status to set for the sale.</param>
    /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
    /// <returns>A Task that represents the asynchronous operation.</returns>
    Task ExecuteAsync(int saleId, SaleStatus newStatus, CancellationToken cancellationToken = default);
}
