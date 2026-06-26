namespace ShoppingTerminal.Data.Models;

/// <summary>
/// Роль пользователя в системе.
/// </summary>
public class Role
{
    /// <summary>
    /// Идентификатор роли.
    /// </summary>
    public int RoleId { get; set; }

    /// <summary>
    /// Наименование роли.
    /// </summary>
    public string RoleName { get; set; } = string.Empty;

    /// <summary>
    /// Пользователи с данной ролью.
    /// </summary>
    public ICollection<User> Users { get; set; }
        = [];
}