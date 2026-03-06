using System.Threading;
using System.Threading.Tasks;
using UTMMRKT.Core.Entities;
using UTMMRKT.Core.Repositories;
using UTMMRKT.Core.UseCases;

namespace UTMMRKT.Application;

public class GetProductByIdUseCaseImpl(IProductRepository productRepository) : IGetProductByIdUseCase
{
    public Task<Product?> ExecuteAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Product ID must be greater than zero.", nameof(id));
        }
        return productRepository.GetByIdAsync(id, cancellationToken);
    }
}
