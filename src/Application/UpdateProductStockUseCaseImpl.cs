using System;
using System.Threading;
using System.Threading.Tasks;
using UTMMRKT.Core.Repositories;
using UTMMRKT.Core.UseCases;

namespace UTMMRKT.Application;

public class UpdateProductStockUseCaseImpl(IProductRepository productRepository) : IUpdateProductStockUseCase
{
    public async Task ExecuteAsync(int productId, int newStock, CancellationToken cancellationToken = default)
    {
        if (productId <= 0)
        {
            throw new ArgumentException("Product ID must be greater than zero.", nameof(productId));
        }
        if (newStock < 0)
        {
            throw new ArgumentException("New stock quantity cannot be negative.", nameof(newStock));
        }

        // Ensure the product exists before attempting to update stock
        var existingProduct = await productRepository.GetByIdAsync(productId, cancellationToken);
        if (existingProduct == null)
        {
            throw new ArgumentException($"Product with ID {productId} not found.", nameof(productId));
        }

        await productRepository.UpdateStockAsync(productId, newStock, cancellationToken);
    }
}
