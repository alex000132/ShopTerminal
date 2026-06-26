namespace ShoppingTerminal.Data.Models;

/// <summary>
/// Заказ покупателя.
/// </summary>
public class Order
{
    /// <summary>
    /// Идентификатор заказа.
    /// </summary>
    public int OrderId { get; set; }

    /// <summary>
    /// Номер заказа.
    /// </summary>
    public int OrderNumber { get; set; }

    /// <summary>
    /// Дата оформления заказа.
    /// </summary>
    public DateTime OrderDate { get; set; }

    /// <summary>
    /// Дата доставки заказа.
    /// </summary>
    public DateTime DeliveryDate { get; set; }

    /// <summary>
    /// Идентификатор клиента.
    /// Для гостя значение отсутствует.
    /// </summary>
    public int? UserId { get; set; }

    /// <summary>
    /// Клиент, оформивший заказ.
    /// </summary>
    public User? User { get; set; }

    /// <summary>
    /// Код получения заказа.
    /// </summary>
    public string ReceiveCode { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор статуса заказа.
    /// </summary>
    public int OrderStatusId { get; set; }

    /// <summary>
    /// Статус заказа.
    /// </summary>
    public OrderStatus? OrderStatus { get; set; }      // ← исправлено

    /// <summary>
    /// Список товаров заказа.
    /// </summary>
    public ICollection<OrderItem> OrderItems { get; set; }
        = [];
}