using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using UTMMRKT.Core.Entities;
using UTMMRKT.Core.Repositories;
using UTMMRKT.Core.UseCases;

namespace UTMMRKT.Application;

/// <summary>
/// Implementation of the LowStockAlert use case.
/// Optimized for .NET 10 Native AOT using primary constructors and C# 14 features.
/// </summary>
public class LowStockAlertUseCaseImpl(IProductRepository productRepository) : ILowStockAlertUseCase
{
    /// <summary>
    /// Executes the business logic to filter products from the repository stream based on a stock threshold.
    /// </summary>
    /// <param name="threshold">Maximum stock level to consider 'low'.</param>
    /// <param name="ct">Token for cooperative cancellation.</param>
    /// <returns>Asynchronous stream of low-stock products.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when threshold is negative.</exception>
    public async IAsyncEnumerable<Product> ExecuteAsync(int threshold, [EnumeratorCancellation] CancellationToken ct = default)
    {
        // Validation of input according to C# 14 style (explicit guard as it's a parameter)
        if (threshold < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(threshold), "The low stock threshold cannot be negative.");
        }

        // Efficient memory streaming: No .ToList() or materialization
        await foreach (var product in productRepository.GetAllAsync(ct))
        {
            if (product.Stock <= threshold)
            {
                yield return product;
            }
        }
    }
}
