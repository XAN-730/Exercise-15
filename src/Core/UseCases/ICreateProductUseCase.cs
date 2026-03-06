using System.Threading;
using System.Threading.Tasks;
using UTMMRKT.Core.Entities;

namespace UTMMRKT.Core.UseCases;

/// <summary>
/// Defines the use case for creating a new product.
/// Adheres to ISP by isolating this specific product creation operation.
/// </summary>
public interface ICreateProductUseCase
{
    /// <summary>
    /// Executes the use case to create a new product asynchronously.
    /// </summary>
    /// <param name="product">The product domain object to create. ProductID should be 0 for new products.</param>
    /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
    /// <returns>A Task that represents the asynchronous operation, containing the created Product domain object with its generated ID.</returns>
    Task<Product> ExecuteAsync(Product product, CancellationToken cancellationToken = default);
}
