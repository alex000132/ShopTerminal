using Microsoft.EntityFrameworkCore;
using ShoppingTerminal.Data.Database;
using ShoppingTerminal.Data.Models;
using ShoppingTerminal.WPF.Helpers;
using ShoppingTerminal.WPF.Models;
using ShoppingTerminal.WPF.Windows;
using System.Windows;
using System.Windows.Controls;

namespace ShoppingTerminal.WPF;

/// <summary>
/// Главное окно приложения.
/// Отображает список товаров,
/// поиск, фильтрацию, сортировку
/// и добавление товаров в заказ.
/// </summary>
public partial class MainWindow : Window
{
    private readonly AppDbContext _context;

    private List<Product> _products = new();

    public MainWindow(AppDbContext context)
    {
        InitializeComponent();

        _context = context;

        LoadProducts();
        LoadManufacturers();
        ApplyFilters();
    }

    /// <summary>
    /// Загружает список товаров из базы данных.
    /// </summary>
    private void LoadProducts()
    {
        _products = _context.Products
            .Include(x => x.Manufacturer)
            .Include(x => x.Category)
            .ToList();
    }

    /// <summary>
    /// Загружает производителей для фильтрации.
    /// </summary>
    private void LoadManufacturers()
    {
        ManufacturerComboBox.Items.Add("Все производители");

        foreach (var manufacturer in _context.Manufacturers)
        {
            ManufacturerComboBox.Items.Add(manufacturer.Name);
        }

        ManufacturerComboBox.SelectedIndex = 0;
        SortComboBox.SelectedIndex = 0;
    }

    /// <summary>
    /// Обрабатывает изменение параметров поиска и фильтрации.
    /// </summary>
    private void FilterChanged(
        object sender,
        EventArgs e)
    {
        ApplyFilters();
    }

    /// <summary>
    /// Выполняет поиск, фильтрацию и сортировку товаров.
    /// </summary>
    private void ApplyFilters()
    {
        IEnumerable<Product> query = _products;

        string search =
            SearchTextBox.Text
                .ToLower();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(x =>
                x.Name.ToLower()
                    .Contains(search));
        }

        string manufacturer =
            ManufacturerComboBox.SelectedItem?.ToString()
            ?? "Все производители";

        if (manufacturer != "Все производители")
        {
            query = query.Where(x =>
                x.Manufacturer.Name ==
                manufacturer);
        }

        if (decimal.TryParse(
                MinPriceTextBox.Text,
                out decimal minPrice))
        {
            query = query.Where(x =>
                x.Price >= minPrice);
        }

        if (decimal.TryParse(
                MaxPriceTextBox.Text,
                out decimal maxPrice))
        {
            query = query.Where(x =>
                x.Price <= maxPrice);
        }

        switch (SortComboBox.SelectedIndex)
        {
            case 1:
                query = query.OrderBy(x => x.Name);
                break;

            case 2:
                query = query.OrderByDescending(x => x.Name);
                break;

            case 3:
                query = query.OrderBy(x => x.Price);
                break;

            case 4:
                query = query.OrderByDescending(x => x.Price);
                break;
        }

        List<Product> result =
            query.ToList();

        ProductsGrid.ItemsSource = result;

        if (result.Count == 0)
        {
            CountTextBlock.Text =
                $"0 из {_products.Count} (ничего не найдено)";
        }
        else
        {
            CountTextBlock.Text =
                $"{result.Count} из {_products.Count}";
        }
    }

    /// <summary>
    /// Открывает окно авторизации.
    /// </summary>
    private void LoginButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        LoginWindow loginWindow =
            new(_context);

        loginWindow.ShowDialog();
    }

    /// <summary>
    /// Открывает окно корзины.
    /// </summary>
    private void CartButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (!CartStorage.Items.Any())
        {
            MessageBox.Show(
                "Корзина пока пуста.",
                "Информация",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            return;
        }

        CartWindow cartWindow =
            new(_context);

        cartWindow.ShowDialog();
    }

    /// <summary>
    /// Добавляет выбранный товар в заказ.
    /// </summary>
    private void AddToCart_Click(
        object sender,
        RoutedEventArgs e)
    {
        Button button = (Button)sender;

        Product product =
            (Product)button.DataContext;

        var item =
            CartStorage.Items
                .FirstOrDefault(x =>
                    x.Product.ProductId ==
                    product.ProductId);

        if (item == null)
        {
            CartStorage.Items.Add(
                new CartItem
                {
                    Product = product,
                    Quantity = 1
                });

            MessageBox.Show(
                $"Товар \"{product.Name}\" добавлен в заказ.",
                "Успешно",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
        else
        {
            item.Quantity++;

            MessageBox.Show(
                $"Количество товара \"{product.Name}\" увеличено.",
                "Успешно",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}