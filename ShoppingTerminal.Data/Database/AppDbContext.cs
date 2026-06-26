using Microsoft.EntityFrameworkCore;
using ShoppingTerminal.Data.Models;

namespace ShoppingTerminal.Data.Database;

/// <summary>
/// Контекст базы данных приложения.
/// Содержит наборы сущностей и настройки модели.
/// </summary>
public class AppDbContext : DbContext
{
    /// <summary>
    /// Создает экземпляр контекста базы данных.
    /// </summary>
    /// <param name="options">
    /// Параметры подключения к базе данных.
    /// </param>
    public AppDbContext(
        DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// Роли пользователей.
    /// </summary>
    public DbSet<Role> Roles => Set<Role>();

    /// <summary>
    /// Пользователи системы.
    /// </summary>
    public DbSet<User> Users => Set<User>();

    /// <summary>
    /// Категории товаров.
    /// </summary>
    public DbSet<Category> Categories => Set<Category>();

    /// <summary>
    /// Производители товаров.
    /// </summary>
    public DbSet<Manufacturer> Manufacturers => Set<Manufacturer>();

    /// <summary>
    /// Товары.
    /// </summary>
    public DbSet<Product> Products => Set<Product>();

    /// <summary>
    /// Статусы заказов.
    /// </summary>
    public DbSet<OrderStatus> OrderStatuses => Set<OrderStatus>();

    /// <summary>
    /// Заказы.
    /// </summary>
    public DbSet<Order> Orders => Set<Order>();

    /// <summary>
    /// Позиции заказов.
    /// </summary>
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    /// <summary>
    /// Настраивает структуру базы данных.
    /// </summary>
    /// <param name="modelBuilder">
    /// Построитель модели Entity Framework.
    /// </param>
    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Role>()
            .HasIndex(x => x.RoleName)
            .IsUnique();

        modelBuilder.Entity<User>()
            .HasIndex(x => x.Login)
            .IsUnique();

        modelBuilder.Entity<Product>()
            .HasIndex(x => x.Article)
            .IsUnique();

        modelBuilder.Entity<Product>()
            .Property(x => x.Price)
            .HasColumnType("decimal(18,2)");
    }
}