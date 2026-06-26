using Microsoft.EntityFrameworkCore;
using ShoppingTerminal.Data.Database;
using ShoppingTerminal.WPF.Helpers;
using System.Windows;

namespace ShoppingTerminal.WPF.Windows;

/// <summary>
/// Окно авторизации пользователя.
/// </summary>
public partial class LoginWindow : Window
{
    private readonly AppDbContext _context;

    public LoginWindow(AppDbContext context)
    {
        InitializeComponent();

        _context = context;
    }

    /// <summary>
    /// Выполняет вход пользователя в систему.
    /// </summary>
    private void LoginButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(LoginTextBox.Text) ||
            string.IsNullOrWhiteSpace(PasswordBox.Password))
        {
            MessageBox.Show(
                "Введите логин и пароль.",
                "Ошибка ввода",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        var user =
            _context.Users
            .Include(x => x.Role)
            .FirstOrDefault(x =>
                x.Login == LoginTextBox.Text &&
                x.Password == PasswordBox.Password);

        if (user == null)
        {
            MessageBox.Show(
                "Неверный логин или пароль.",
                "Ошибка авторизации",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        CurrentUser.User = user;

        MessageBox.Show(
            $"Здравствуйте, {user.FullName}!",
            "Вход выполнен",
            MessageBoxButton.OK,
            MessageBoxImage.Information);

        DialogResult = true;

        Close();
    }
}