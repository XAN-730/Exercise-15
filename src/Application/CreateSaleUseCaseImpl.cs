using System;
using System.Threading;
using System.Threading.Tasks;
using UTMMRKT.Core.Entities;
using UTMMRKT.Core.Repositories;
using UTMMRKT.Core.UseCases;

namespace UTMMRKT.Application;

/// <summary>
/// Implementation of the Create Sale Use Case.
/// Utilizes C# 14 Primary Constructor for dependency injection.
/// </summary>
public class CreateSaleUseCaseImpl(ISaleRepository saleRepository) : ICreateSaleUseCase
{
    public async Task<Sale> ExecuteAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        try
        {
            // Business Rule: SaleDate is already initialized in Sale.cs or can be init-only.
            // Persist the new sale using the repository.
            return await saleRepository.AddAsync(sale, cancellationToken);
        }
        catch (Exception ex)
        {
            // Error handling as per requirements.
            throw new InvalidOperationException($"Error recording the sale with Folio {sale.Folio}: {ex.Message}", ex);
        }
    }
}
