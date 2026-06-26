using Microsoft.EntityFrameworkCore;
using ShoppingTerminal.Data.Database;
using ShoppingTerminal.Data.Models;
using System.Windows;

namespace ShoppingTerminal.WPF.Windows;

/// <summary>
/// Окно управления заказами.
/// Доступно администраторам и менеджерам.
/// </summary>
public partial class ManageOrdersWindow : Window
{
    private readonly AppDbContext _context;

    public ManageOrdersWindow(
        AppDbContext context)
    {
        InitializeComponent();

        _context = context;

        LoadOrders();
    }

    /// <summary>
    /// Загружает список заказов из базы данных.
    /// </summary>
    private void LoadOrders()
    {
        List<Order> orders =
            _context.Orders
                .Include(x => x.User)
                .Include(x => x.OrderStatus)
                .ToList();

        OrdersGrid.ItemsSource = orders;

        if (!orders.Any())
        {
            MessageBox.Show(
                "В системе отсутствуют заказы.",
                "Информация",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }

    /// <summary>
    /// Обновляет список заказов.
    /// </summary>
    private void RefreshButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        LoadOrders();

        MessageBox.Show(
            "Список заказов обновлён.",
            "Успешно",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }
}