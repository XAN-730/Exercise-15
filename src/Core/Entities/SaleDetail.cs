namespace UTMMRKT.Core.Entities;

/// <summary>
/// Representa el detalle de una venta específica.
/// Mantiene la independencia de precios históricos.
/// </summary>
public class SaleDetail(Product product, int quantity)
{
    public Product Product { get; } = product ?? throw new ArgumentNullException(nameof(product));
    
    public int Quantity 
    { 
        get => field; 
        set => field = value > 0 ? value : throw new ArgumentException("La cantidad debe ser mayor a cero."); 
    } = quantity;

    // Captura el precio actual del producto al momento de crear el detalle
    public decimal UnitPrice { get; init; } = product.Price;

    // Propiedad calculada
    public decimal TotalDetail => UnitPrice * Quantity;
}
