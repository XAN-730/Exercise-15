using System;
using System.Threading;
using System.Threading.Tasks;
using UTMMRKT.Core.Entities;
using UTMMRKT.Core.Repositories;
using UTMMRKT.Core.UseCases;

namespace UTMMRKT.Application;

public class UpdateProductUseCaseImpl(IProductRepository productRepository) : IUpdateProductUseCase
{
    public async Task ExecuteAsync(Product product, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(product, nameof(product));

        if (product.ProductID <= 0)
        {
            throw new ArgumentException("Product ID must be greater than zero for updates.", nameof(product.ProductID));
        }
        
        // Ensure the product exists before attempting to update
        var existingProduct = await productRepository.GetByIdAsync(product.ProductID, cancellationToken);
        if (existingProduct == null)
        {
            throw new ArgumentException($"Product with ID {product.ProductID} not found.", nameof(product.ProductID));
        }

        // Basic validation for product data
        if (string.IsNullOrWhiteSpace(product.Name))
        {
            throw new ArgumentException("Product name cannot be empty.", nameof(product.Name));
        }
        if (string.IsNullOrWhiteSpace(product.SKU))
        {
            throw new ArgumentException("Product SKU cannot be empty.", nameof(product.SKU));
        }
        // Price and Stock validation is already handled by 'field' keyword in Product.cs
        // and would throw if invalid values are assigned.

        await productRepository.UpdateAsync(product, cancellationToken);
    }
}
