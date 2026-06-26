using ShoppingTerminal.WPF.Models;

namespace ShoppingTerminal.WPF.Helpers;

/// <summary>
/// Хранилище текущего заказа.
/// Используется для временного хранения
/// товаров в корзине.
/// </summary>
public static class CartStorage
{
    /// <summary>
    /// Список товаров корзины.
    /// </summary>
    public static List<CartItem> Items { get; }
        = [];
}