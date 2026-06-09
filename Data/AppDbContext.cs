using Microsoft.EntityFrameworkCore;
using EmployeeApp.Models;

namespace EmployeeApp.Data;

/// <summary>
/// Контекст базы данных приложения
/// </summary>
public class AppDbContext : DbContext
{
    public DbSet<Position> Positions { get; set; }
    public DbSet<Employee> Employees { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=employees.db");
    }

    /// <summary>
    /// Инициализация базы данных: создание и заполнение начальными данными
    /// </summary>
    public void InitializeDatabase()
    {
        Database.EnsureCreated();

        if (!Positions.Any())
        {
            var positions = new[]
            {
                new Position { Name = "Программист" },
                new Position { Name = "Тестировщик" },
                new Position { Name = "Аналитик" },
                new Position { Name = "Менеджер" }
            };
            Positions.AddRange(positions);
            SaveChanges();
        }

        if (!Employees.Any())
        {
            var positions = Positions.ToList();
            var employees = new[]
            {
                new Employee { Name = "Иванов Иван", PositionId = positions[0].Id, Salary = 120 },
                new Employee { Name = "Петров Петр", PositionId = positions[0].Id, Salary = 150 },
                new Employee { Name = "Сидоров Сидор", PositionId = positions[0].Id, Salary = 130 },
                new Employee { Name = "Кузнецова Анна", PositionId = positions[1].Id, Salary = 90 },
                new Employee { Name = "Смирнова Елена", PositionId = positions[1].Id, Salary = 95 },
                new Employee { Name = "Попов Андрей", PositionId = positions[2].Id, Salary = 110 },
                new Employee { Name = "Васильев Дмитрий", PositionId = positions[2].Id, Salary = 115 },
                new Employee { Name = "Морозова Ольга", PositionId = positions[2].Id, Salary = 108 },
                new Employee { Name = "Новиков Алексей", PositionId = positions[3].Id, Salary = 140 },
                new Employee { Name = "Федорова Татьяна", PositionId = positions[3].Id, Salary = 145 },
                new Employee { Name = "Волков Сергей", PositionId = positions[3].Id, Salary = 135 },
                new Employee { Name = "Зайцев Николай", PositionId = positions[0].Id, Salary = 125 }
            };
            Employees.AddRange(employees);
            SaveChanges();
        }
    }
}