namespace ShoppingTerminal.Data.Models;

/// <summary>
/// Производитель товара.
/// </summary>
public class Manufacturer
{
    /// <summary>
    /// Идентификатор производителя.
    /// </summary>
    public int ManufacturerId { get; set; }

    /// <summary>
    /// Наименование производителя.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Список товаров производителя.
    /// </summary>
    public ICollection<Product> Products { get; set; }
        = [];
}