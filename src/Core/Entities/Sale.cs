using System.Collections.Generic;
using System.Linq;

namespace UTMMRKT.Core.Entities;

/// <summary>
/// Representa una venta completa en el dominio UTMMRKT.
/// Actúa como agregador para los detalles de venta.
/// </summary>
public class Sale(int saleID, string? folio = null)
{
    public int SaleID 
    { 
        get => field; 
        init => field = value >= 0 ? value : throw new ArgumentException("Sale ID cannot be negative.");
    } = saleID;

    public int? ClienteID { get; set; }
    public Customer? Customer { get; set; }

    public string Folio { get; set; } = folio ?? $"VEN-{Guid.NewGuid().ToString("N")[..8].ToUpper()}";
    
    public DateTime SaleDate { get; init; } = DateTime.Now;
    public SaleStatus Status { get; set; } = SaleStatus.Pending;
    public List<SaleDetail> Details { get; init; } = [];

    // Propiedades calculadas dinámicamente
    public int TotalItems => Details.Sum(d => d.Quantity);
    public decimal TotalSale => Details.Sum(d => d.TotalDetail);
}
