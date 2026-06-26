namespace ShoppingTerminal.Data.Models;

/// <summary>
/// Позиция заказа.
/// Содержит информацию о товаре, его количестве и стоимости.
/// </summary>
public class OrderItem
{
    /// <summary>
    /// Идентификатор позиции заказа.
    /// </summary>
    public int OrderItemId { get; set; }

    /// <summary>
    /// Идентификатор заказа.
    /// </summary>
    public int OrderId { get; set; }

    /// <summary>
    /// Заказ.
    /// </summary>
    public Order? Order { get; set; }

    /// <summary>
    /// Идентификатор товара.
    /// </summary>
    public int ProductId { get; set; }

    /// <summary>
    /// Товар.
    /// </summary>
    public Product? Product { get; set; }

    /// <summary>
    /// Количество товара.
    /// </summary>
    public int Quantity { get; set; }

    /// <summary>
    /// Цена товара на момент заказа.
    /// </summary>
    public decimal Price { get; set; }
}