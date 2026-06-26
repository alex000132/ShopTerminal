using ShoppingTerminal.Data.Models;

namespace ShoppingTerminal.WPF.Models;

/// <summary>
/// Товар в корзине.
/// </summary>
public class CartItem
{
    /// <summary>
    /// Товар.
    /// </summary>
    public Product Product { get; set; } = null!;

    /// <summary>
    /// Количество товара.
    /// </summary>
    public int Quantity { get; set; }

    /// <summary>
    /// Общая стоимость позиции.
    /// </summary>
    public decimal TotalPrice =>
        Product.Price * Quantity;
}