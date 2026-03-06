using System.Threading;
using System.Threading.Tasks;

namespace UTMMRKT.Core.UseCases;

/// <summary>
/// Defines the use case for updating the stock quantity of a product.
/// Adheres to ISP by isolating this specific product update operation.
/// </summary>
public interface IUpdateProductStockUseCase
{
    /// <summary>
    /// Executes the use case to update the stock of a product asynchronously.
    /// </summary>
    /// <param name="productId">The unique identifier of the product whose stock is to be updated.</param>
    /// <param name="newStock">The new stock quantity for the product.</param>
    /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
    /// <returns>A Task that represents the asynchronous operation.</returns>
    Task ExecuteAsync(int productId, int newStock, CancellationToken cancellationToken = default);
}
