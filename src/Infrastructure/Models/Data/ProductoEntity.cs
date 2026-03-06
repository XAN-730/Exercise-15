namespace UTMMRKT.Infrastructure.Models.Data;

/// <summary>
/// Mapeo directo de la tabla dbo.Producto.
/// Optimizado para Native AOT con C# 14 'field'.
/// </summary>
public partial class ProductoEntity(int productoID, string sku)
{
    public int ProductoID { get; } = productoID;
    public string SKU { get; } = sku;
    
    public string Nombre { get; set; } = string.Empty;
    public string? Marca { get; set; }

    public decimal Precio
    {
        get => field;
        set => field = value >= 0 ? value : throw new ArgumentException("El Precio no puede ser negativo.");
    }

    public int Stock
    {
        get => field;
        set => field = value >= 0 ? value : throw new ArgumentException("El Stock no puede ser negativo.");
    }
}
