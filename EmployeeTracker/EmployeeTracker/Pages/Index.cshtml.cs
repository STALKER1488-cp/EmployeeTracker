using EmployeeTracker.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracker.Pages;
[Authorize]
public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    public List<Employee> Employees { get; set; } = new();

    [BindProperty]
    public Employee NewEmployee { get; set; } = new();

    public async Task OnGetAsync()
    {
        Employees = await _context.Employees.ToListAsync();
    }

    public async Task<IActionResult> OnPostAddAsync()
    {
        if (!ModelState.IsValid)
        {
            Employees = await _context.Employees.ToListAsync();
            return Page();
        }
        if (string.IsNullOrWhiteSpace(NewEmployee.Department))
        {
            NewEmployee.Department = "Общий";
        }

        _context.Employees.Add(NewEmployee);
        await _context.SaveChangesAsync();
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostLogoutAsync(int id)
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToPage();
    }
}
