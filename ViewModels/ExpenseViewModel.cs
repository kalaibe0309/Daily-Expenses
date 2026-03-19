using DailyExpenses.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DailyExpenses.ViewModels;

public class ExpenseViewModel
{
    public Expense Expense { get; set; } = new();
    public IEnumerable<SelectListItem> Categories { get; set; } = Enumerable.Empty<SelectListItem>();
    public IEnumerable<SelectListItem> PaymentMethods { get; set; } = Enumerable.Empty<SelectListItem>();
}

public class ExpenseFilterViewModel
{
    public int? CategoryId { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? PaymentMethod { get; set; }
    public string? SearchTerm { get; set; }
    public string SortBy { get; set; } = "date_desc";
}

public class DashboardViewModel
{
    public decimal TotalThisMonth { get; set; }
    public decimal TotalThisWeek { get; set; }
    public decimal TotalToday { get; set; }
    public decimal TotalAllTime { get; set; }
    public int ExpenseCountThisMonth { get; set; }
    public List<Expense> RecentExpenses { get; set; } = new();
    public List<CategorySummary> CategorySummaries { get; set; } = new();
    public List<DailyTotal> DailyTotals { get; set; } = new();
    public Dictionary<string, decimal> MonthlyTotals { get; set; } = new();
}

public class CategorySummary
{
    public string CategoryName { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public decimal Total { get; set; }
    public int Count { get; set; }
    public decimal Percentage { get; set; }
}

public class DailyTotal
{
    public DateTime Date { get; set; }
    public decimal Total { get; set; }
}
