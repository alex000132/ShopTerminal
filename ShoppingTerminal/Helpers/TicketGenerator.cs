using System.Text;
using ShoppingTerminal.Data.Models;

namespace ShoppingTerminal.WPF.Helpers;

/// <summary>
/// Генератор талона заказа.
/// </summary>
public static class TicketGenerator
{
    /// <summary>
    /// Формирует текст талона заказа.
    /// </summary>
    /// <param name="order">
    /// Заказ для формирования талона.
    /// </param>
    /// <returns>
    /// Строка с информацией о заказе.
    /// </returns>
    public static string CreateTicket(
        Order order)
    {
        StringBuilder builder = new();

        builder.AppendLine(
            $"Номер заказа: {order.OrderNumber}");

        builder.AppendLine(
            $"Дата заказа: {order.OrderDate}");

        builder.AppendLine(
            $"Код получения: {order.ReceiveCode}");

        return builder.ToString();
    }
}