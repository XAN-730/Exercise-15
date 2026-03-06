using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using UTMMRKT.Core.Entities;
using UTMMRKT.Core.Repositories;
using UTMMRKT.Core.UseCases;

namespace UTMMRKT.Application;

/// <summary>
/// Implementation of the Fetch All Sales Use Case.
/// Uses IAsyncEnumerable and yield return for Native AOT streaming.
/// </summary>
public class FetchAllSalesUseCaseImpl(ISaleRepository saleRepository) : IFetchAllSalesUseCase
{
    public async IAsyncEnumerable<Sale> ExecuteAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        // Delegate directly to the repository using asynchronous iterator for optimal memory usage.
        await foreach (var sale in saleRepository.GetAllAsync(cancellationToken).WithCancellation(cancellationToken))
        {
            yield return sale;
        }
    }
}
