using EmployeeCore.Shared.Models;
using EmployeeCore.Shared.Services;
using EmployeeCore.Shared.Validators;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EmployeeApp.RazorPages.Pages;

public class CreateModel : PageModel
{
    private readonly IEmployeeRepository _repository;

    public CreateModel(IEmployeeRepository repository)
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

    public void OnGet()
    {
        Employee = new Employee
        {
            HireDate = DateTime.Today
        };
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        // Additional validation
        var (isValid, errors) = EmployeeValidator.Validate(Employee);
        if (!isValid)
        {
            foreach (var error in errors)
            {
                ModelState.AddModelError(string.Empty, error);
            }
            return Page();
        }

        await _repository.CreateAsync(Employee);
        return RedirectToPage("./Index", new { sort = SortState.Column, dir = SortState.Direction });
    }
}
