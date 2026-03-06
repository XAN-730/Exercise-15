using UTMMRKT.Core.Entities;
using UTMMRKT.Infrastructure.Models.Data;

namespace UTMMRKT.Infrastructure.Mappers;

/// <summary>
/// Provides extension methods for bidirectional conversion between 
/// persistence entities and the Customer domain.
/// Optimized for Native AOT (Zero-Reflection).
/// </summary>
public static class CustomerMapper
{
    /// <summary>
    /// Transforms an infrastructure entity (CustomerEntity) to a domain object (Customer).
    /// </summary>
    public static Customer ToDomain(this CustomerEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return new Customer(
            customerID: entity.CustomerId,
            fullName: entity.FullName,
            email: entity.Email,
            isActive: entity.IsActive
        );
    }

    /// <summary>
    /// Transforms a domain object (Customer) to its infrastructure entity (CustomerEntity).
    /// </summary>
    public static CustomerEntity ToEntity(this Customer domain)
    {
        ArgumentNullException.ThrowIfNull(domain);

        return new CustomerEntity(
            customerId: domain.CustomerID,
            fullName: domain.FullName,
            email: domain.Email,
            isActive: domain.IsActive
        );
    }
}
