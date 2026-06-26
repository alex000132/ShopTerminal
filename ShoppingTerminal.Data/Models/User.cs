namespace ShoppingTerminal.Data.Models;

/// <summary>
/// Пользователь системы.
/// </summary>
public class User
{
    /// <summary>
    /// Идентификатор пользователя.
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// ФИО пользователя.
    /// </summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Логин пользователя.
    /// </summary>
    public string Login { get; set; } = string.Empty;

    /// <summary>
    /// Пароль пользователя.
    /// </summary>
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор роли.
    /// </summary>
    public int RoleId { get; set; }

    /// <summary>
    /// Роль пользователя.
    /// </summary>
    public Role? Role { get; set; }

    /// <summary>
    /// Заказы пользователя.
    /// </summary>
    public ICollection<Order> Orders { get; set; }
        = [];
}