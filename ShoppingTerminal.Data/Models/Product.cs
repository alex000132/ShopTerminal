namespace ShoppingTerminal.Data.Models;

/// <summary>
/// Товар книжного магазина.
/// </summary>
public class Product
{
    /// <summary>
    /// Идентификатор товара.
    /// </summary>
    public int ProductId { get; set; }

    /// <summary>
    /// Артикул товара.
    /// </summary>
    public string Article { get; set; } = string.Empty;

    /// <summary>
    /// Наименование товара.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Единица измерения.
    /// </summary>
    public string Unit { get; set; } = string.Empty;

    /// <summary>
    /// Цена товара.
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Автор книги.
    /// </summary>
    public string Author { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор производителя.
    /// </summary>
    public int ManufacturerId { get; set; }

    /// <summary>
    /// Производитель товара.
    /// </summary>
    public Manufacturer? Manufacturer { get; set; }

    /// <summary>
    /// Идентификатор категории.
    /// </summary>
    public int CategoryId { get; set; }

    /// <summary>
    /// Категория товара.
    /// </summary>
    public Category? Category { get; set; }

    /// <summary>
    /// Размер скидки.
    /// </summary>
    public int Discount { get; set; }

    /// <summary>
    /// Количество на складе.
    /// </summary>
    public int StockQuantity { get; set; }

    /// <summary>
    /// Описание товара.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Имя файла изображения товара.
    /// </summary>
    public string Photo { get; set; } = string.Empty;

    /// <summary>
    /// Позиции заказов, содержащие данный товар.
    /// </summary>
    public ICollection<OrderItem> OrderItems { get; set; }
        = [];
}