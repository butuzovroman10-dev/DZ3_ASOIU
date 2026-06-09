namespace EmployeeApp.Models;

/// <summary>
/// Должность (справочная таблица, сторона "один")
/// </summary>
public class Position
{
    /// <summary>
    /// Идентификатор должности (первичный ключ)
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Название должности
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Навигационное свойство: работники на этой должности
    /// </summary>
    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}