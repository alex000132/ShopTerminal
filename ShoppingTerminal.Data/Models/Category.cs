namespace ShoppingTerminal.Data.Models;

/// <summary>
/// Категория товаров.
/// </summary>
public class Category
{
    /// <summary>
    /// Идентификатор категории.
    /// </summary>
    public int CategoryId { get; set; }

    /// <summary>
    /// Наименование категории.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Список товаров категории.
    /// </summary>
    public ICollection<Product> Products { get; set; }
        = [];
}