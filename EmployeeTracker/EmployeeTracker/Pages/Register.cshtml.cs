using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using EmployeeTracker.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracker.Pages;

public class RegisterModel : PageModel
{
    private readonly AppDbContext _context;

    public RegisterModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public string Username { get; set; } = string.Empty;

    [BindProperty]
    public string Password { get; set; } = string.Empty;

    [BindProperty]
    public string ConfirmPassword { get; set; } = string.Empty;

    public string? ErrorMessage { get; set; }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Заполните все поля";
            return Page();
        }

        if (Password != ConfirmPassword)
        {
            ErrorMessage = "Пароли не совпадают";
            return Page();
        }

        // Проверяем, не занят ли логин
        var exists = await _context.Users.AnyAsync(u => u.Username == Username.Trim());
        if (exists)
        {
            ErrorMessage = "Пользователь с таким логином уже существует";
            return Page();
        }

        // Хэшируем пароль и сохраняем нового пользователя
        var hash = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(Password)));
        var newUser = new User
        {
            Username = Username.Trim(),
            PasswordHash = hash
        };

        _context.Users.Add(newUser);
        await _context.SaveChangesAsync();

        // Сразу авторизуем пользователя после регистрации
        var claims = new List<Claim> { new Claim(ClaimTypes.Name, newUser.Username) };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
        return RedirectToPage("/Index");
    }
}
