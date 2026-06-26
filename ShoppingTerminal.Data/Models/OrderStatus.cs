namespace ShoppingTerminal.Data.Models;

/// <summary>
/// Статус заказа.
/// </summary>
public class OrderStatus
{
    /// <summary>
    /// Идентификатор статуса.
    /// </summary>
    public int OrderStatusId { get; set; }

    /// <summary>
    /// Наименование статуса.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Заказы с данным статусом.
    /// </summary>
    public ICollection<Order> Orders { get; set; }
        = [];
}