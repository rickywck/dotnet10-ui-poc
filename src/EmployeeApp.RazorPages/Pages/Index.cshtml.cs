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

    [BindProperty(SupportsGet = true)]
    public string[]? Dept { get; set; }

    /// <summary>The department filter, limited to departments that currently exist.</summary>
    public EmployeeDepartmentFilter FilterState { get; private set; } = EmployeeDepartmentFilter.None;

    public IReadOnlyList<string> DepartmentOptions { get; private set; } = [];

    /// <summary>Whether any employee exists at all, as opposed to none matching the filter.</summary>
    public bool HasEmployees { get; private set; }

    public List<Employee> Employees { get; set; } = new();

    public async Task OnGetAsync()
    {
        var all = await _repository.GetAllAsync();
        HasEmployees = all.Count > 0;
        DepartmentOptions = EmployeeDepartmentFilter.Options(all);
        FilterState = EmployeeDepartmentFilter.Parse(Dept).RestrictTo(DepartmentOptions);
        Employees = FilterState.Apply(SortState.Apply(all));
    }

    /// <summary>Appends the current sort and filter to <paramref name="url"/>, so the user returns to the same view.</summary>
    public string WithListState(string url) => FilterState.AppendTo(SortState.AppendTo(url));
}
