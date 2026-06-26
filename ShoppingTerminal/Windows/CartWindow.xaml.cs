using ShoppingTerminal.Data.Database;
using ShoppingTerminal.Data.Models;
using ShoppingTerminal.WPF.Helpers;
using System.IO;
using System.Windows;

namespace ShoppingTerminal.WPF.Windows;

/// <summary>
/// Окно просмотра корзины и оформления заказа.
/// </summary>
public partial class CartWindow : Window
{
    private readonly AppDbContext _context;

    public CartWindow(AppDbContext context)
    {
        InitializeComponent();

        _context = context;

        CartGrid.ItemsSource =
            CartStorage.Items;

        TotalTextBlock.Text =
            $"Сумма заказа: {CartStorage.Items.Sum(x => x.TotalPrice)} руб.";
    }

    /// <summary>
    /// Создает заказ и сохраняет его в базе данных.
    /// Формирует талон и позволяет сохранить его в txt-файл.
    /// </summary>
    private void CreateOrder_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (!CartStorage.Items.Any())
        {
            MessageBox.Show(
                "Для оформления заказа добавьте хотя бы один товар.",
                "Корзина пуста",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        Random random = new();

        string receiveCode =
            random.Next(100, 999)
                  .ToString();

        Order order = new()
        {
            OrderNumber =
                _context.Orders.Any()
                    ? _context.Orders.Max(x => x.OrderNumber) + 1
                    : 1,

            OrderDate =
                DateTime.Now,

            DeliveryDate =
                DateTime.Now.AddDays(3),

            ReceiveCode =
                receiveCode,

            UserId =
                CurrentUser.User?.UserId,

            OrderStatusId = 1
        };

        _context.Orders.Add(order);

        _context.SaveChanges();

        string ticket =
            TicketGenerator
                .CreateTicket(order);

        Microsoft.Win32.SaveFileDialog dialog =
            new()
            {
                Filter =
                "Text files|*.txt"
            };

        if (dialog.ShowDialog() == true)
        {
            File.WriteAllText(
                dialog.FileName,
                ticket);

            MessageBox.Show(
                "Талон успешно сохранён.",
                "Сохранение",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        MessageBox.Show(
            $"Заказ №{order.OrderNumber} успешно оформлен.\n\nКод получения: {receiveCode}",
            "Заказ создан",
            MessageBoxButton.OK,
            MessageBoxImage.Information);

        Close();
    }
}