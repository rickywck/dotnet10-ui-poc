using EmployeeCore.Shared.Models;
using EmployeeCore.Shared.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EmployeeApp.RazorPages.Pages;

public class DeleteModel : PageModel
{
    private readonly IEmployeeRepository _repository;

    public DeleteModel(IEmployeeRepository repository)
    {
        _repository = repository;
    }

    [BindProperty]
    public Employee Employee { get; set; } = new();

    // Sort state of the employee list, carried through so the user returns to the same order.
    [BindProperty(SupportsGet = true)]
    public string? Sort { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Dir { get; set; }

    public EmployeeSort SortState => EmployeeSort.Parse(Sort, Dir);

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var employee = await _repository.GetByIdAsync(id);
        if (employee == null)
        {
            return NotFound();
        }

        Employee = employee;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var deleted = await _repository.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound();
        }

        return RedirectToPage("./Index", new { sort = SortState.Column, dir = SortState.Direction });
    }
}
