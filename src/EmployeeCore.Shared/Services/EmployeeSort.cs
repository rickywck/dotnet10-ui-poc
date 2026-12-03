using EmployeeCore.Shared.Models;

namespace EmployeeCore.Shared.Services;

/// <summary>
/// Single-column sort state for the employee list, shared by all three UI apps so they
/// parse the URL, toggle and order rows identically. The state lives in the URL as
/// <c>?sort=&lt;column&gt;&amp;dir=asc|desc</c>; no sort means the default order (ID ascending).
/// </summary>
public readonly record struct EmployeeSort
{
    public const string SortParameter = "sort";
    public const string DirectionParameter = "dir";

    public const string Ascending = "asc";
    public const string Descending = "desc";

    /// <summary>Sortable column keys, in table order. The Actions column is not sortable.</summary>
    public static readonly IReadOnlyList<string> Columns = ["id", "name", "email", "department", "hiredate", "salary"];

    // Ordinal comparison keeps the order identical across server and WebAssembly runtimes,
    // which may ship different culture data.
    private static readonly StringComparer TextComparer = StringComparer.OrdinalIgnoreCase;

    private EmployeeSort(string column, bool isDescending)
    {
        Column = column;
        IsDescending = isDescending;
    }

    /// <summary>The sorted column key, or <c>null</c> when the default order is active.</summary>
    public string? Column { get; }

    public bool IsDescending { get; }

    public bool IsActive => Column is not null;

    /// <summary>The URL value of the direction, or <c>null</c> when no sort is active.</summary>
    public string? Direction => IsActive ? (IsDescending ? Descending : Ascending) : null;

    /// <summary>
    /// Reads the sort state from URL values. An unknown column or direction (or a missing one)
    /// yields the default order instead of an error.
    /// </summary>
    public static EmployeeSort Parse(string? column, string? direction)
    {
        var key = Columns.FirstOrDefault(c => string.Equals(c, column?.Trim(), StringComparison.OrdinalIgnoreCase));
        if (key is null)
        {
            return default;
        }

        return direction?.Trim().ToLowerInvariant() switch
        {
            Ascending => new EmployeeSort(key, isDescending: false),
            Descending => new EmployeeSort(key, isDescending: true),
            _ => default
        };
    }

    /// <summary>
    /// The state after clicking <paramref name="column"/>'s header:
    /// unsorted → ascending → descending → unsorted. A different column starts at ascending.
    /// </summary>
    public EmployeeSort Toggle(string column)
    {
        var target = Parse(column, Ascending);
        if (!target.IsActive || Column != target.Column)
        {
            return target;
        }

        return IsDescending ? default : new EmployeeSort(target.Column!, isDescending: true);
    }

    public bool IsSortedBy(string column) => IsActive && string.Equals(Column, column, StringComparison.OrdinalIgnoreCase);

    /// <summary>▲ / ▼ for the active column, empty for every other column.</summary>
    public string IndicatorFor(string column) => IsSortedBy(column) ? (IsDescending ? "▼" : "▲") : string.Empty;

    /// <summary>The <c>aria-sort</c> value for a header cell, or <c>null</c> to omit the attribute.</summary>
    public string? AriaSortFor(string column) => IsSortedBy(column) ? (IsDescending ? "descending" : "ascending") : null;

    /// <summary>Query string carrying this state (e.g. <c>?sort=name&amp;dir=asc</c>), or empty for the default order.</summary>
    public string ToQueryString() => IsActive ? $"?{SortParameter}={Column}&{DirectionParameter}={Direction}" : string.Empty;

    /// <summary>Appends this state to a URL that may already have a query string; returns it unchanged for the default order.</summary>
    public string AppendTo(string url) =>
        !IsActive ? url : url + (url.Contains('?') ? "&" + ToQueryString()[1..] : ToQueryString());

    /// <summary>
    /// Orders employees by this state. Rows that compare equal are ordered by ID ascending,
    /// so the result is deterministic; with no sort active the order is ID ascending.
    /// </summary>
    public List<Employee> Apply(IEnumerable<Employee> employees)
    {
        IOrderedEnumerable<Employee> ordered = Column switch
        {
            "name" => OrderBy(employees, e => e.FullName, TextComparer),
            "email" => OrderBy(employees, e => e.Email, TextComparer),
            "department" => OrderBy(employees, e => e.Department, TextComparer),
            "hiredate" => OrderBy(employees, e => e.HireDate, Comparer<DateTime>.Default),
            "salary" => OrderBy(employees, e => e.Salary, Comparer<decimal>.Default),
            "id" => OrderBy(employees, e => e.Id, Comparer<int>.Default),
            _ => employees.OrderBy(e => e.Id)
        };

        return ordered.ThenBy(e => e.Id).ToList();
    }

    private IOrderedEnumerable<Employee> OrderBy<TKey>(IEnumerable<Employee> employees, Func<Employee, TKey> key, IComparer<TKey> comparer) =>
        IsDescending ? employees.OrderByDescending(key, comparer) : employees.OrderBy(key, comparer);
}
