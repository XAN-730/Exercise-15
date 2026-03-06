using UTMMRKT.Core.Entities;
using UTMMRKT.Infrastructure.Models.Data;

namespace UTMMRKT.Infrastructure.Mappers;

/// <summary>
/// Provee métodos de extensión para la conversión bidireccional entre 
/// las entidades de persistencia y el dominio de Productos.
/// Optimizado para Native AOT (Zero-Reflection).
/// </summary>
public static class ProductMapper
{
    /// <summary>
    /// Transforma una entidad de infraestructura (ProductoEntity) al objeto de dominio (Product).
    /// </summary>
    public static Product ToDomain(this ProductoEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return new Product(
            productID: entity.ProductoID,
            name: entity.Nombre,
            sku: entity.SKU,
            brand: entity.Marca ?? string.Empty
        )
        {
            Price = entity.Precio,
            Stock = entity.Stock
        };
    }

    /// <summary>
    /// Transforma un objeto de dominio (Product) a su entidad de infraestructura (ProductoEntity).
    /// </summary>
    public static ProductoEntity ToEntity(this Product domain)
    {
        ArgumentNullException.ThrowIfNull(domain);

        return new ProductoEntity(
            productoID: domain.ProductID,
            sku: domain.SKU
        )
        {
            Nombre = domain.Name,
            Marca = domain.Brand,
            Precio = domain.Price,
            Stock = domain.Stock
        };
    }
}
