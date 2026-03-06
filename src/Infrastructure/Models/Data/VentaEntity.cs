namespace UTMMRKT.Infrastructure.Models.Data;

/// <summary>
/// Mapeo directo de la tabla dbo.Venta.
/// Optimizado para Native AOT con C# 14 'field'.
/// </summary>
public partial class VentaEntity(int ventaID, string folio)
{
    public int VentaID { get; } = ventaID;
    public string Folio { get; } = folio;
    public int? ClienteID { get; set; }

    public DateTime FechaVenta { get; set; } = DateTime.Now;
    public int TotalArticulos { get; set; }
    public decimal TotalVenta { get; set; }

    public byte Estatus
    {
        get => field;
        set => field = (value >= 1 && value <= 3) ? value : throw new ArgumentException("Estatus de venta inválido.");
    }
}
