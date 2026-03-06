using System.Threading;
using System.Threading.Tasks;
using UTMMRKT.Core.Entities;
using UTMMRKT.Core.Repositories;
using UTMMRKT.Core.UseCases;

namespace UTMMRKT.Application;

/// <summary>
/// Implementation of the Fetch Customer By ID Use Case.
/// Uses Primary Constructor for dependency injection.
/// </summary>
public class GetByIdCustomerUseCaseImpl(ICustomerRepository customerRepository) : IFetchCustomerByIdUseCase
{
    public async Task<Customer?> ExecuteAsync(int id, CancellationToken cancellationToken = default)
    {
        var customer = await customerRepository.GetByIdAsync(id, cancellationToken);
        
        if (customer == null)
        {
            throw new KeyNotFoundException($"No customer was found with the provided ID: {id}");
        }

        return customer;
    }
}
