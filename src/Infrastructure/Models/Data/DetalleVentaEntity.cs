namespace UTMMRKT.Infrastructure.Models.Data;

/// <summary>
/// Mapeo directo de la tabla dbo.DetalleVenta.
/// Optimizado para Native AOT con C# 14 'field'.
/// </summary>
public partial class DetalleVentaEntity(int detalleID, int ventaID, int productoID)
{
    public int DetalleID { get; } = detalleID;
    public int VentaID { get; } = ventaID;
    public int ProductoID { get; } = productoID;

    public decimal PrecioUnitario
    {
        get => field;
        set => field = value >= 0 ? value : throw new ArgumentException("El PrecioUnitario no puede ser negativo.");
    }

    public int Cantidad
    {
        get => field;
        set => field = value > 0 ? value : throw new ArgumentException("La Cantidad debe ser mayor a cero.");
    }

    // Columna calculada en SQL: TotalDetalle AS (PrecioUnitario * Cantidad)
    public decimal TotalDetalle => PrecioUnitario * Cantidad;
}
