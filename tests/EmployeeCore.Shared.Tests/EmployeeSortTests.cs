using EmployeeCore.Shared.Models;
using EmployeeCore.Shared.Services;

namespace EmployeeCore.Shared.Tests;

public class EmployeeSortTests
{
    private static Employee Emp(int id, string first = "A", string last = "A", string email = "a@x.com",
        string department = "Dept", string hireDate = "2020-01-01", decimal salary = 1000m) => new()
    {
        Id = id,
        FirstName = first,
        LastName = last,
        Email = email,
        Department = department,
        HireDate = DateTime.Parse(hireDate),
        Salary = salary
    };

    private static int[] Ids(IEnumerable<Employee> employees) => employees.Select(e => e.Id).ToArray();

    [Fact]
    public void Default_order_is_id_ascending()
    {
        var sorted = default(EmployeeSort).Apply([Emp(3), Emp(1), Emp(2)]);

        Assert.Equal([1, 2, 3], Ids(sorted));
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("", "")]
    [InlineData("bogus", "asc")]
    [InlineData("actions", "asc")]
    [InlineData("name", "sideways")]
    [InlineData("name", null)]
    [InlineData(null, "desc")]
    public void Unknown_or_missing_parameters_fall_back_to_default_order(string? column, string? direction)
    {
        var sort = EmployeeSort.Parse(column, direction);

        Assert.False(sort.IsActive);
        Assert.Equal([1, 2, 3], Ids(sort.Apply([Emp(2), Emp(3), Emp(1)])));
        Assert.Equal("/", sort.AppendTo("/"));
    }

    [Theory]
    [InlineData("Name", "ASC", "name", false)]
    [InlineData("hiredate", "desc", "hiredate", true)]
    [InlineData(" salary ", " Desc ", "salary", true)]
    public void Parse_normalizes_valid_parameters(string column, string direction, string expectedColumn, bool expectedDescending)
    {
        var sort = EmployeeSort.Parse(column, direction);

        Assert.Equal(expectedColumn, sort.Column);
        Assert.Equal(expectedDescending, sort.IsDescending);
    }

    [Fact]
    public void Toggle_cycles_unsorted_ascending_descending_unsorted()
    {
        var unsorted = default(EmployeeSort);

        var ascending = unsorted.Toggle("name");
        Assert.Equal(("name", "asc"), (ascending.Column, ascending.Direction));

        var descending = ascending.Toggle("name");
        Assert.Equal(("name", "desc"), (descending.Column, descending.Direction));

        var back = descending.Toggle("name");
        Assert.False(back.IsActive);
        Assert.Null(back.Direction);
    }

    [Fact]
    public void Toggle_on_another_column_starts_ascending_and_drops_previous_sort()
    {
        var sort = EmployeeSort.Parse("name", "desc").Toggle("salary");

        Assert.Equal(("salary", "asc"), (sort.Column, sort.Direction));
        Assert.Equal(string.Empty, sort.IndicatorFor("name"));
    }

    [Fact]
    public void Indicator_and_aria_sort_only_on_active_column()
    {
        var asc = EmployeeSort.Parse("email", "asc");
        var desc = EmployeeSort.Parse("email", "desc");

        Assert.Equal("▲", asc.IndicatorFor("email"));
        Assert.Equal("ascending", asc.AriaSortFor("email"));
        Assert.Equal("▼", desc.IndicatorFor("email"));
        Assert.Equal("descending", desc.AriaSortFor("email"));
        foreach (var other in EmployeeSort.Columns.Where(c => c != "email"))
        {
            Assert.Equal(string.Empty, asc.IndicatorFor(other));
            Assert.Null(asc.AriaSortFor(other));
        }
    }

    [Fact]
    public void Salary_sorts_numerically()
    {
        var employees = new[] { Emp(1, salary: 75000m), Emp(2, salary: 9000m), Emp(3, salary: 100000m) };

        Assert.Equal([2, 1, 3], Ids(EmployeeSort.Parse("salary", "asc").Apply(employees)));
        Assert.Equal([3, 1, 2], Ids(EmployeeSort.Parse("salary", "desc").Apply(employees)));
    }

    [Fact]
    public void Hire_date_sorts_chronologically()
    {
        var employees = new[] { Emp(1, hireDate: "2021-03-01"), Emp(2, hireDate: "2019-12-31"), Emp(3, hireDate: "2020-06-15") };

        Assert.Equal([2, 3, 1], Ids(EmployeeSort.Parse("hiredate", "asc").Apply(employees)));
        Assert.Equal([1, 3, 2], Ids(EmployeeSort.Parse("hiredate", "desc").Apply(employees)));
    }

    [Fact]
    public void Id_sorts_numerically()
    {
        var employees = new[] { Emp(10), Emp(9), Emp(100) };

        Assert.Equal([9, 10, 100], Ids(EmployeeSort.Parse("id", "asc").Apply(employees)));
        Assert.Equal([100, 10, 9], Ids(EmployeeSort.Parse("id", "desc").Apply(employees)));
    }

    [Fact]
    public void Name_sorts_by_full_name_ignoring_case()
    {
        var employees = new[] { Emp(1, "bob", "Zed"), Emp(2, "Alice", "Young"), Emp(3, "alice", "Adams") };

        // "alice Adams" < "Alice Young" < "bob Zed"
        Assert.Equal([3, 2, 1], Ids(EmployeeSort.Parse("name", "asc").Apply(employees)));
    }

    [Fact]
    public void Text_columns_ignore_case()
    {
        var employees = new[] { Emp(1, email: "b@x.com", department: "sales"), Emp(2, email: "A@x.com", department: "Engineering"), Emp(3, email: "c@x.com", department: "HR") };

        Assert.Equal([2, 1, 3], Ids(EmployeeSort.Parse("email", "asc").Apply(employees)));
        Assert.Equal([2, 3, 1], Ids(EmployeeSort.Parse("department", "asc").Apply(employees)));
    }

    [Theory]
    [InlineData("asc")]
    [InlineData("desc")]
    public void Ties_are_ordered_by_id_ascending_in_both_directions(string direction)
    {
        var employees = new[] { Emp(4, department: "HR"), Emp(2, department: "hr"), Emp(3, department: "Sales"), Emp(1, department: "HR") };

        var expected = direction == "asc" ? new[] { 1, 2, 4, 3 } : new[] { 3, 1, 2, 4 };
        Assert.Equal(expected, Ids(EmployeeSort.Parse("department", direction).Apply(employees)));
    }

    [Fact]
    public void Single_employee_toggles_without_error()
    {
        var sort = default(EmployeeSort);
        for (var i = 0; i < 3; i++)
        {
            sort = sort.Toggle("name");
            Assert.Equal([1], Ids(sort.Apply([Emp(1)])));
        }
    }

    [Theory]
    [InlineData("/", "/?sort=name&dir=desc")]
    [InlineData("/edit/5", "/edit/5?sort=name&dir=desc")]
    [InlineData("/delete/5?handler=confirm", "/delete/5?handler=confirm&sort=name&dir=desc")]
    public void AppendTo_adds_sort_to_url(string url, string expected)
    {
        Assert.Equal(expected, EmployeeSort.Parse("name", "desc").AppendTo(url));
    }
}
