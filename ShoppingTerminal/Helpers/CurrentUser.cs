using ShoppingTerminal.Data.Models;

namespace ShoppingTerminal.WPF.Helpers;

/// <summary>
/// Информация о текущем пользователе.
/// </summary>
public static class CurrentUser
{
    /// <summary>
    /// Текущий авторизованный пользователь.
    /// </summary>
    public static User? User { get; set; }

    /// <summary>
    /// Признак авторизации пользователя.
    /// </summary>
    public static bool IsAuthorized =>
        User != null;
}