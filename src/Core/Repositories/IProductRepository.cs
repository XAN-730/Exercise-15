using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UTMMRKT.Core.Entities;

namespace UTMMRKT.Core.Repositories;

/// <summary>
/// Criterios de búsqueda para filtrar productos en el repositorio.
/// Diseñado como record para inmutabilidad y compatibilidad AOT.
/// </summary>
public record ProductFilter(
    string? Name = null,
    string? SKU = null,
    string? Brand = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null
);

/// <summary>
/// Define el contrato de persistencia para la entidad Product.
/// Sigue principios de Clean Architecture y está optimizado para .NET 10 Native AOT.
/// </summary>
public interface IProductRepository
{
    /// <summary>
    /// Obtiene todos los productos mediante streaming asíncrono.
    /// </summary>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>Una secuencia asíncrona de productos.</returns>
    IAsyncEnumerable<Product> GetAllAsync(CancellationToken ct = default);

    /// <summary>
    /// Obtiene un producto por su identificador único.
    /// </summary>
    /// <param name="id">ID del producto.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>El producto si existe, de lo contrario null.</returns>
    Task<Product?> GetByIdAsync(int id, CancellationToken ct = default);

    /// <summary>
    /// Busca productos que coincidan con los criterios especificados.
    /// </summary>
    /// <param name="filter">Objeto con criterios de filtrado.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>Una secuencia asíncrona de productos filtrados.</returns>
    IAsyncEnumerable<Product> FindAsync(ProductFilter filter, CancellationToken ct = default);

    /// <summary>
    /// Persiste un nuevo producto en el sistema.
    /// </summary>
    /// <param name="product">Entidad de dominio a añadir.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>El ID del producto creado.</returns>
    Task<int> AddAsync(Product product, CancellationToken ct = default);

    /// <summary>
    /// Actualiza la información de un producto existente.
    /// </summary>
    /// <param name="product">Entidad de dominio con cambios.</param>
    /// <param name="ct">Token de cancelación.</param>
    Task UpdateAsync(Product product, CancellationToken ct = default);

    /// <summary>
    /// Realiza una actualización atómica del stock de un producto.
    /// </summary>
    /// <param name="id">ID del producto.</param>
    /// <param name="newStock">Nueva cantidad en stock.</param>
    /// <param name="ct">Token de cancelación.</param>
    Task UpdateStockAsync(int id, int newStock, CancellationToken ct = default);

    /// <summary>
    /// Elimina un producto por su ID.
    /// </summary>
    /// <param name="id">ID del producto a eliminar.</param>
    /// <param name="ct">Token de cancelación.</param>
    Task DeleteAsync(int id, CancellationToken ct = default);
}
