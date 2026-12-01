using EmployeeTracker.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTracker.Pages;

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

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var emp = await _context.Employees.FindAsync(id);
        if (emp != null)
        {
            _context.Employees.Remove(emp);
            await _context.SaveChangesAsync();
        }
        return RedirectToPage();
    }
}
