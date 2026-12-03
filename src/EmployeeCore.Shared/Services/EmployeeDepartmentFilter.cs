using EmployeeCore.Shared.Models;

namespace EmployeeCore.Shared.Services;

/// <summary>
/// Multi-select Department filter for the employee list, shared by all three UI apps so they
/// build the options, parse the URL and match rows identically. The state lives in the URL as a
/// repeated parameter (<c>?dept=HR&amp;dept=IT</c>) — the shape a plain GET form with checkboxes
/// produces; no selection means every employee is shown.
/// </summary>
/// <remarks>
/// Departments are compared ignoring case and surrounding whitespace, matching how the table
/// displays them (HTML collapses the whitespace).
/// </remarks>
public sealed class EmployeeDepartmentFilter
{
    public const string Parameter = "dept";

    public static readonly EmployeeDepartmentFilter None = new([]);

    // Ordinal comparison keeps options and URLs identical across server and WebAssembly runtimes,
    // which may ship different culture data (same reason as EmployeeSort).
    private static readonly StringComparer DepartmentComparer = StringComparer.OrdinalIgnoreCase;

    private EmployeeDepartmentFilter(IReadOnlyList<string> selected)
    {
        Selected = selected;
    }

    /// <summary>The selected departments, without duplicates, in option order.</summary>
    public IReadOnlyList<string> Selected { get; }

    public bool IsActive => Selected.Count > 0;

    /// <summary>
    /// The distinct departments present in <paramref name="employees"/>, alphabetically (ignoring case).
    /// Values that differ only in case or surrounding whitespace are one option; its label is the
    /// ordinally smallest spelling, so the label does not depend on row order. Blank values are skipped.
    /// </summary>
    public static IReadOnlyList<string> Options(IEnumerable<Employee> employees) =>
        Normalize(employees.Select(e => e.Department));

    /// <summary>
    /// Reads the selection from URL values. Blank values and duplicates are dropped; whether the
    /// departments still exist is checked by <see cref="RestrictTo"/>.
    /// </summary>
    public static EmployeeDepartmentFilter Parse(IEnumerable<string?>? values) =>
        values is null ? None : new EmployeeDepartmentFilter(Normalize(values));

    /// <summary>
    /// Keeps only the selected departments that are among <paramref name="options"/>, spelled as the option.
    /// Unknown departments are ignored; if none are left the filter is inactive and everyone is shown.
    /// </summary>
    public EmployeeDepartmentFilter RestrictTo(IReadOnlyList<string> options)
    {
        var selected = new HashSet<string>(Selected, DepartmentComparer);
        return new EmployeeDepartmentFilter(options.Where(selected.Contains).ToList());
    }

    public bool IsSelected(string department) => Selected.Contains(department.Trim(), DepartmentComparer);

    /// <summary>
    /// The employees whose department equals any selected department (ignoring case), keeping their order.
    /// With no selection every employee is returned.
    /// </summary>
    public List<Employee> Apply(IEnumerable<Employee> employees) =>
        IsActive ? employees.Where(e => IsSelected(e.Department ?? string.Empty)).ToList() : employees.ToList();

    /// <summary>Query string carrying this state (e.g. <c>?dept=HR&amp;dept=IT</c>), or empty with no selection.</summary>
    public string ToQueryString() =>
        IsActive ? "?" + string.Join("&", Selected.Select(d => $"{Parameter}={Uri.EscapeDataString(d)}")) : string.Empty;

    /// <summary>Appends this state to a URL that may already have a query string; returns it unchanged with no selection.</summary>
    public string AppendTo(string url) =>
        !IsActive ? url : url + (url.Contains('?') ? "&" + ToQueryString()[1..] : ToQueryString());

    private static List<string> Normalize(IEnumerable<string?> values) =>
        values
            .Select(v => v?.Trim())
            .Where(v => !string.IsNullOrEmpty(v))
            .GroupBy(v => v!, DepartmentComparer)
            .Select(g => g.Min(StringComparer.Ordinal)!)
            .OrderBy(v => v, DepartmentComparer)
            .ThenBy(v => v, StringComparer.Ordinal)
            .ToList();
}
