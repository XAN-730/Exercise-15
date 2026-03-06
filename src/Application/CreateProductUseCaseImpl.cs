using System;
using System.Threading;
using System.Threading.Tasks;
using UTMMRKT.Core.Entities;
using UTMMRKT.Core.Repositories;
using UTMMRKT.Core.UseCases;

namespace UTMMRKT.Application;

public class CreateProductUseCaseImpl(IProductRepository productRepository) : ICreateProductUseCase
{
    public async Task<Product> ExecuteAsync(Product product, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(product, nameof(product));

        if (product.ProductID != 0)
        {
            throw new ArgumentException("ProductID must be 0 for new products.", nameof(product));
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
        if (product.Price < 0) // Already validated by 'field' in Product.cs, but good to double check
        {
            throw new ArgumentException("Product price cannot be negative.", nameof(product.Price));
        }
        if (product.Stock < 0) // Already validated by 'field' in Product.cs, but good to double check
        {
            throw new ArgumentException("Product stock cannot be negative.", nameof(product.Stock));
        }

        var newProductId = await productRepository.AddAsync(product, cancellationToken);
        
        // Return the product with its newly generated ID
        return new Product(newProductId, product.Name, product.SKU, product.Brand)
        {
            Price = product.Price,
            Stock = product.Stock
        };
    }
}
