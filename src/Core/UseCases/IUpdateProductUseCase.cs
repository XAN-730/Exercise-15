using System.Threading;
using System.Threading.Tasks;
using UTMMRKT.Core.Entities;

namespace UTMMRKT.Core.UseCases;

/// <summary>
/// Defines the use case for updating an existing product.
/// Adheres to ISP by isolating this specific product update operation.
/// </summary>
public interface IUpdateProductUseCase
{
    /// <summary>
    /// Executes the use case to update an existing product asynchronously.
    /// </summary>
    /// <param name="product">The product domain object with updated values. ProductID must be set.</param>
    /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
    /// <returns>A Task that represents the asynchronous operation.</returns>
    Task ExecuteAsync(Product product, CancellationToken cancellationToken = default);
}
