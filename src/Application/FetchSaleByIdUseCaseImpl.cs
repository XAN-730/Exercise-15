using System.Threading;
using System.Threading.Tasks;
using UTMMRKT.Core.Entities;
using UTMMRKT.Core.Repositories;
using UTMMRKT.Core.UseCases;

namespace UTMMRKT.Application;

/// <summary>
/// Implementation of the Fetch Sale By ID Use Case.
/// Uses Primary Constructor for dependency injection.
/// </summary>
public class FetchSaleByIdUseCaseImpl(ISaleRepository saleRepository) : IFetchSaleByIdUseCase
{
    public async Task<Sale?> ExecuteAsync(int id, CancellationToken cancellationToken = default)
    {
        var sale = await saleRepository.GetByIdAsync(id, cancellationToken);
        
        if (sale == null)
        {
            throw new KeyNotFoundException($"No sale was found with the provided ID: {id}");
        }

        return sale;
    }
}
