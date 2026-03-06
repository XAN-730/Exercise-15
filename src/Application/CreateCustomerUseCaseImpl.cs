using System.Threading;
using System.Threading.Tasks;
using UTMMRKT.Core.Entities;
using UTMMRKT.Core.Repositories;
using UTMMRKT.Core.UseCases;

namespace UTMMRKT.Application;

/// <summary>
/// Implementation of the Register Customer Use Case.
/// Utilizes C# 14 Primary Constructor for dependency injection.
/// </summary>
public class CreateCustomerUseCaseImpl(ICustomerRepository customerRepository) : IRegisterCustomerUseCase
{
    public async Task<Customer> ExecuteAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        // 1. Business Logic: Check if email already exists
        var existingCustomer = await customerRepository.GetByEmailAsync(customer.Email, cancellationToken);
        
        if (existingCustomer != null)
        {
            throw new InvalidOperationException("There is already a customer registered with that email address.");
        }

        // 2. Persist the new customer
        return await customerRepository.AddAsync(customer, cancellationToken);
    }
}
