using Microsoft.EntityFrameworkCore;

namespace EmployeeTracker.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        Database.EnsureCreated(); // Автоматически создаст файл БД при запуске
    }

    public DbSet<Employee> Employees => Set<Employee>();
}
