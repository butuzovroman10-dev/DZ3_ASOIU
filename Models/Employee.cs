namespace EmployeeApp.Models;

/// <summary>
/// Работник (основная таблица, сторона "много")
/// </summary>
public class Employee
{
    /// <summary>
    /// Идентификатор работника (первичный ключ)
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Идентификатор должности (внешний ключ)
    /// </summary>
    public int PositionId { get; set; }

    /// <summary>
    /// Навигационное свойство: должность работника
    /// </summary>
    public Position? Position { get; set; }

    /// <summary>
    /// Имя работника
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Зарплата (тыс. руб./мес.)
    /// </summary>
    public decimal Salary { get; set; }
}