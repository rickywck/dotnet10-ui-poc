using EmployeeCore.Shared.Models;
using EmployeeCore.Shared.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EmployeeApp.RazorPages.Pages;

public class IndexModel : PageModel
{
    private readonly IEmployeeRepository _repository;

    public IndexModel(IEmployeeRepository repository)
    {
        _repository = repository;
    }

    public static readonly (string Column, string Label)[] SortableHeaders =
    [
        ("id", "ID"), ("name", "Name"), ("email", "Email"),
        ("department", "Department"), ("hiredate", "Hire Date"), ("salary", "Salary")
    ];

    [BindProperty(SupportsGet = true)]
    public string? Sort { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Dir { get; set; }

    public EmployeeSort SortState => EmployeeSort.Parse(Sort, Dir);

    public List<Employee> Employees { get; set; } = new();

    public async Task OnGetAsync()
    {
        Employees = SortState.Apply(await _repository.GetAllAsync());
    }
}
