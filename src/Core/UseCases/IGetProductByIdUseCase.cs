using System.Threading;
using System.Threading.Tasks;
using UTMMRKT.Core.Entities;

namespace UTMMRKT.Core.UseCases;

/// <summary>
/// Defines the use case for retrieving a single product by its unique identifier.
/// Adheres to ISP by isolating this specific product query operation.
/// </summary>
public interface IGetProductByIdUseCase
{
    /// <summary>
    /// Executes the use case to retrieve a product by its ID asynchronously.
    /// </summary>
    /// <param name="id">The unique identifier of the product.</param>
    /// <param name="cancellationToken">A token to observe while waiting for the task to complete.</param>
    /// <returns>A Task that represents the asynchronous operation, containing the Product domain object if found, otherwise null.</returns>
    Task<Product?> ExecuteAsync(int id, CancellationToken cancellationToken = default);
}
