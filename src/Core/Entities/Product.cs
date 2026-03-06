namespace UTMMRKT.Core.Entities;

/// <summary>
/// Representa un producto puro del dominio UTMMRKT.
/// Optimizado con C# 14 'field' keyword para validaciones.
/// </summary>
public class Product(int productID, string name, string sku, string brand)
{
    public int ProductID { get; } = productID;
    public string Name { get; set; } = name;
    public string SKU { get; set; } = sku;
    public string Brand { get; set; } = brand;

    public decimal Price
    {
        get => field;
        set => field = value < 0 ? throw new ArgumentException("El precio no puede ser negativo.") : value;
    }

    public int Stock
    {
        get => field;
        set => field = value < 0 ? throw new ArgumentException("El stock no puede ser negativo.") : value;
    }
}
