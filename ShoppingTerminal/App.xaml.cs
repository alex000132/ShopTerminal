using Microsoft.EntityFrameworkCore;
using ShoppingTerminal.Data.Database;
using ShoppingTerminal.WPF;
using System.Windows;

namespace ShoppingTerminal;

public partial class App : Application
{
    protected override void OnStartup(
        StartupEventArgs e)
    {
        base.OnStartup(e);

        var options =
            new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(
                "Server=(localdb)\\MSSQLLocalDB;Database=ShoppingTerminalDb;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;

        AppDbContext context =
            new(options);

        MainWindow window =
            new(context);

        window.Show();
    }
}