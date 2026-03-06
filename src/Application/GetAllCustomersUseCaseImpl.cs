using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using UTMMRKT.Core.Entities;
using UTMMRKT.Core.Repositories;
using UTMMRKT.Core.UseCases;

namespace UTMMRKT.Application;

/// <summary>
/// Implementation of the Fetch All Customers Use Case.
/// Uses IAsyncEnumerable and yield return for Native AOT compatibility.
/// </summary>
public class GetAllCustomersUseCaseImpl(ICustomerRepository customerRepository) : IFetchAllCustomersUseCase
{
    public async Task<IAsyncEnumerable<Customer>> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        // Not actually needed to be async Task since we return IAsyncEnumerable, 
        // but the interface might define it this way if it was expected to do some async work before starting the stream.
        // However, based on the prompt, it should be an async iterator.
        // Wait, the interface says: IAsyncEnumerable<Customer> ExecuteAsync(...)
        // Let's check the interface again.
        return await Task.FromResult(StreamCustomers(cancellationToken));
    }

    private async IAsyncEnumerable<Customer> StreamCustomers([EnumeratorCancellation] CancellationToken ct)
    {
        await foreach (var customer in customerRepository.GetAllAsync(ct).WithCancellation(ct))
        {
            yield return customer;
        }
    }

    // Explicit implementation to match interface if it returns IAsyncEnumerable directly
    IAsyncEnumerable<Customer> IFetchAllCustomersUseCase.ExecuteAsync(CancellationToken cancellationToken)
    {
        return StreamCustomers(cancellationToken);
    }
}
