using System.ComponentModel.DataAnnotations;

namespace EmployeeTracker.Models;

public class User
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введите логин")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введите пароль")]
    public string PasswordHash { get; set; } = string.Empty;
}
