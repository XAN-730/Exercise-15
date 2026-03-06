using System.Collections.Generic;
using System.Linq;
using UTMMRKT.Core.Entities;
using UTMMRKT.Infrastructure.Models.Data;

namespace UTMMRKT.Infrastructure.Mappers;

/// <summary>
/// Provee métodos de extensión para el mapeo profundo (Deep Mapping) de Ventas.
/// Implementado con C# 14 Extension Members para máxima eficiencia AOT.
/// </summary>
public static class SaleMapper
{
    /// <summary>
    /// Transforma una VentaEntity a un objeto de dominio Sale.
    /// Requiere la lista de detalles y un diccionario de productos para resolver dependencias.
    /// </summary>
    public static Sale ToDomain(
        this VentaEntity entity, 
        IEnumerable<DetalleVentaEntity> details, 
        IDictionary<int, Product> products)
    {
        ArgumentNullException.ThrowIfNull(entity);
        ArgumentNullException.ThrowIfNull(details);
        ArgumentNullException.ThrowIfNull(products);

        var sale = new Sale(entity.VentaID, entity.Folio)
        {
            ClienteID = entity.ClienteID,
            SaleDate = entity.FechaVenta,
            Status = (SaleStatus)(entity.Estatus - 1)
        };

        foreach (var detailEntity in details)
        {
            if (products.TryGetValue(detailEntity.ProductoID, out var product))
            {
                sale.Details.Add(detailEntity.ToDomain(product));
            }
        }

        return sale;
    }

    /// <summary>
    /// Transforma un DetalleVentaEntity a un objeto de dominio SaleDetail.
    /// </summary>
    public static SaleDetail ToDomain(this DetalleVentaEntity entity, Product product)
    {
        ArgumentNullException.ThrowIfNull(entity);
        ArgumentNullException.ThrowIfNull(product);

        return new SaleDetail(product, entity.Cantidad)
        {
            UnitPrice = entity.PrecioUnitario
        };
    }

    /// <summary>
    /// Transforma un objeto Sale de dominio a su entidad de persistencia VentaEntity.
    /// </summary>
    public static VentaEntity ToEntity(this Sale domain)
    {
        ArgumentNullException.ThrowIfNull(domain);

        return new VentaEntity(domain.SaleID, domain.Folio)
        {
            ClienteID = domain.ClienteID,
            FechaVenta = domain.SaleDate,
            Estatus = (byte)(domain.Status + 1),
            TotalArticulos = domain.TotalItems,
            TotalVenta = domain.TotalSale
        };
    }

    /// <summary>
    /// Transforma un SaleDetail a su entidad de persistencia DetalleVentaEntity.
    /// </summary>
    public static DetalleVentaEntity ToEntity(this SaleDetail domain, int ventaId, int detalleId = 0)
    {
        ArgumentNullException.ThrowIfNull(domain);

        return new DetalleVentaEntity(detalleId, ventaId, domain.Product.ProductID)
        {
            PrecioUnitario = domain.UnitPrice,
            Cantidad = domain.Quantity
        };
    }

    /// <summary>
    /// Transforma recursivamente todos los detalles de una venta a entidades de persistencia.
    /// </summary>
    public static IEnumerable<DetalleVentaEntity> ToEntities(this Sale domain)
    {
        ArgumentNullException.ThrowIfNull(domain);
        return domain.Details.Select(d => d.ToEntity(domain.SaleID));
    }
}
