using EmployeeCore.Shared.Models;
using EmployeeCore.Shared.Services;

namespace EmployeeCore.Shared.Tests;

public class EmployeeDepartmentFilterTests
{
    private static Employee Emp(int id, string department) => new()
    {
        Id = id,
        FirstName = "A",
        LastName = "A",
        Email = "a@x.com",
        Department = department,
        HireDate = new DateTime(2020, 1, 1),
        Salary = 1000m
    };

    private static int[] Ids(IEnumerable<Employee> employees) => employees.Select(e => e.Id).ToArray();

    private static readonly Employee[] Staff =
    [
        Emp(1, "IT"), Emp(2, "HR"), Emp(3, "Sales"), Emp(4, "it"), Emp(5, " HR "), Emp(6, "R&D")
    ];

    private static EmployeeDepartmentFilter Filter(params string[] values) =>
        EmployeeDepartmentFilter.Parse(values).RestrictTo(EmployeeDepartmentFilter.Options(Staff));

    // Building the option list

    [Fact]
    public void Options_are_distinct_and_alphabetical_ignoring_case_and_whitespace()
    {
        var options = EmployeeDepartmentFilter.Options(Staff);

        Assert.Equal(["HR", "IT", "R&D", "Sales"], options);
    }

    [Fact]
    public void Options_sort_alphabetically_ignoring_case()
    {
        var options = EmployeeDepartmentFilter.Options([Emp(1, "sales"), Emp(2, "Engineering"), Emp(3, "finance")]);

        Assert.Equal(["Engineering", "finance", "sales"], options);
    }

    [Fact]
    public void Option_label_for_case_variants_does_not_depend_on_row_order()
    {
        Assert.Equal(["HR"], EmployeeDepartmentFilter.Options([Emp(1, "hr"), Emp(2, "HR")]));
        Assert.Equal(["HR"], EmployeeDepartmentFilter.Options([Emp(1, "HR"), Emp(2, "hr")]));
    }

    [Fact]
    public void Options_skip_blank_departments_and_are_empty_without_employees()
    {
        Assert.Equal(["IT"], EmployeeDepartmentFilter.Options([Emp(1, "  "), Emp(2, ""), Emp(3, "IT")]));
        Assert.Empty(EmployeeDepartmentFilter.Options([]));
    }

    [Fact]
    public void Options_reflect_current_data()
    {
        Assert.DoesNotContain("Sales", EmployeeDepartmentFilter.Options(Staff.Where(e => e.Id != 3)));
        Assert.Contains("Legal", EmployeeDepartmentFilter.Options([.. Staff, Emp(7, "Legal")]));
    }

    // Matching

    [Fact]
    public void Single_department_shows_only_its_employees()
    {
        Assert.Equal([3], Ids(Filter("Sales").Apply(Staff)));
    }

    [Fact]
    public void Several_departments_are_combined_with_or()
    {
        Assert.Equal([1, 3, 4], Ids(Filter("IT", "Sales").Apply(Staff)));
    }

    [Fact]
    public void All_departments_selected_shows_everyone()
    {
        var filter = Filter([.. EmployeeDepartmentFilter.Options(Staff)]);

        Assert.True(filter.IsActive);
        Assert.Equal(Ids(Staff), Ids(filter.Apply(Staff)));
    }

    [Fact]
    public void Apply_keeps_the_incoming_order_so_it_combines_with_sort()
    {
        var sorted = EmployeeSort.Parse("id", "desc").Apply(Staff);

        Assert.Equal([5, 4, 2, 1], Ids(Filter("HR", "IT").Apply(sorted)));
    }

    // Case-insensitivity

    [Theory]
    [InlineData("it")]
    [InlineData("IT")]
    [InlineData("  iT ")]
    public void Matching_ignores_case_and_surrounding_whitespace(string value)
    {
        var filter = Filter(value);

        Assert.Equal(["IT"], filter.Selected);
        Assert.Equal([1, 4], Ids(filter.Apply(Staff)));
    }

    [Fact]
    public void Employee_department_with_whitespace_matches()
    {
        Assert.Equal([2, 5], Ids(Filter("hr").Apply(Staff)));
    }

    [Fact]
    public void Duplicate_values_in_url_count_once()
    {
        Assert.Equal(["IT"], Filter("IT", "it", "IT").Selected);
    }

    // Empty selection

    [Fact]
    public void No_selection_shows_everyone()
    {
        foreach (var filter in new[] { EmployeeDepartmentFilter.None, EmployeeDepartmentFilter.Parse(null), Filter(), Filter("", "  ") })
        {
            Assert.False(filter.IsActive);
            Assert.Equal(Ids(Staff), Ids(filter.Apply(Staff)));
            Assert.Equal("/", filter.AppendTo("/"));
        }
    }

    // Unknown values

    [Fact]
    public void Unknown_departments_are_ignored()
    {
        var filter = Filter("Marketing", "Sales");

        Assert.Equal(["Sales"], filter.Selected);
        Assert.Equal([3], Ids(filter.Apply(Staff)));
    }

    [Fact]
    public void Only_unknown_departments_show_everyone()
    {
        var filter = Filter("Marketing", "Legal");

        Assert.False(filter.IsActive);
        Assert.Equal(Ids(Staff), Ids(filter.Apply(Staff)));
    }

    [Fact]
    public void Selected_department_with_no_matching_rows_yields_empty_list()
    {
        // The options come from all data, the rows may be a subset — the "no matching employees" case.
        var filter = Filter("Sales");

        Assert.Empty(filter.Apply(Staff.Where(e => e.Id != 3)));
    }

    // URL

    [Fact]
    public void Selection_is_kept_in_option_order_spelled_as_option()
    {
        Assert.Equal(["IT", "Sales"], Filter("sales", "it").Selected);
    }

    [Theory]
    [InlineData("/", "/?dept=IT&dept=Sales")]
    [InlineData("/?sort=name&dir=asc", "/?sort=name&dir=asc&dept=IT&dept=Sales")]
    public void AppendTo_adds_filter_to_url(string url, string expected)
    {
        Assert.Equal(expected, Filter("Sales", "IT").AppendTo(url));
    }

    [Fact]
    public void Url_values_are_encoded_and_round_trip()
    {
        var options = EmployeeDepartmentFilter.Options([Emp(1, "R&D"), Emp(2, "Sales & Marketing"), Emp(3, "Économie")]);
        var filter = EmployeeDepartmentFilter.Parse(options).RestrictTo(options);

        var query = filter.ToQueryString();

        Assert.Equal("?dept=R%26D&dept=Sales%20%26%20Marketing&dept=%C3%89conomie", query);
        var values = query[1..].Split('&').Select(p => Uri.UnescapeDataString(p.Split('=')[1]));
        Assert.Equal(filter.Selected, EmployeeDepartmentFilter.Parse(values).RestrictTo(options).Selected);
    }

    [Fact]
    public void IsSelected_ignores_case()
    {
        var filter = Filter("Sales");

        Assert.True(filter.IsSelected("SALES"));
        Assert.False(filter.IsSelected("IT"));
    }
}
