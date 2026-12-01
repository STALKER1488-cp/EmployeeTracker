using System.ComponentModel.DataAnnotations;

namespace EmployeeTracker.Models;

public class Employee
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введите ФИО")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Укажите должность")]
    public string Position { get; set; } = string.Empty;

    public string? Department { get; set; } = "Общий";

    public DateTime HireDate { get; set; } = DateTime.Today;
}
