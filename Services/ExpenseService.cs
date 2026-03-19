using DailyExpenses.Data;
using DailyExpenses.Models;
using DailyExpenses.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace DailyExpenses.Services;

public class ExpenseService : IExpenseService
{
    private readonly ApplicationDbContext _context;

    public ExpenseService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Expense>> GetAllAsync(ExpenseFilterViewModel? filter = null)
    {
        var query = _context.Expenses
            .Include(e => e.Category)
            .AsQueryable();

        if (filter != null)
        {
            if (filter.CategoryId.HasValue)
                query = query.Where(e => e.CategoryId == filter.CategoryId.Value);

            if (filter.StartDate.HasValue)
                query = query.Where(e => e.ExpenseDate >= filter.StartDate.Value);

            if (filter.EndDate.HasValue)
                query = query.Where(e => e.ExpenseDate <= filter.EndDate.Value);

            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
                query = query.Where(e =>
                    e.Title.Contains(filter.SearchTerm) ||
                    (e.Description != null && e.Description.Contains(filter.SearchTerm)));

            if (!string.IsNullOrWhiteSpace(filter.PaymentMethod) &&
                Enum.TryParse<PaymentMethod>(filter.PaymentMethod, out var pm))
                query = query.Where(e => e.PaymentMethod == pm);

            query = filter.SortBy switch
            {
                "date_asc" => query.OrderBy(e => e.ExpenseDate),
                "amount_desc" => query.OrderByDescending(e => e.Amount),
                "amount_asc" => query.OrderBy(e => e.Amount),
                "title_asc" => query.OrderBy(e => e.Title),
                _ => query.OrderByDescending(e => e.ExpenseDate)
            };
        }
        else
        {
            query = query.OrderByDescending(e => e.ExpenseDate);
        }

        return await query.ToListAsync();
    }

    public async Task<Expense?> GetByIdAsync(int id)
    {
        return await _context.Expenses
            .Include(e => e.Category)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<Expense> CreateAsync(Expense expense)
    {
        expense.CreatedAt = DateTime.UtcNow;
        _context.Expenses.Add(expense);
        await _context.SaveChangesAsync();
        return expense;
    }

    public async Task<Expense> UpdateAsync(Expense expense)
    {
        expense.UpdatedAt = DateTime.UtcNow;
        _context.Expenses.Update(expense);
        await _context.SaveChangesAsync();
        return expense;
    }

    public async Task DeleteAsync(int id)
    {
        var expense = await _context.Expenses.FindAsync(id);
        if (expense != null)
        {
            _context.Expenses.Remove(expense);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<DashboardViewModel> GetDashboardDataAsync()
    {
        var now = DateTime.Today;
        var startOfMonth = new DateTime(now.Year, now.Month, 1);
        var startOfWeek = now.AddDays(-(int)now.DayOfWeek);
        var last30Days = now.AddDays(-30);

        var allExpenses = await _context.Expenses
            .Include(e => e.Category)
            .ToListAsync();

        var thisMonthExpenses = allExpenses.Where(e => e.ExpenseDate >= startOfMonth).ToList();
        var thisWeekExpenses = allExpenses.Where(e => e.ExpenseDate >= startOfWeek).ToList();
        var todayExpenses = allExpenses.Where(e => e.ExpenseDate.Date == now).ToList();

        var categoryTotals = thisMonthExpenses
            .GroupBy(e => e.Category!)
            .Select(g => new CategorySummary
            {
                CategoryName = g.Key.Name,
                Color = g.Key.Color,
                Icon = g.Key.Icon ?? "bi bi-tag",
                Total = g.Sum(e => e.Amount),
                Count = g.Count()
            })
            .OrderByDescending(c => c.Total)
            .ToList();

        var monthTotal = thisMonthExpenses.Sum(e => e.Amount);
        foreach (var cat in categoryTotals)
            cat.Percentage = monthTotal > 0 ? Math.Round(cat.Total / monthTotal * 100, 1) : 0;

        var dailyTotals = allExpenses
            .Where(e => e.ExpenseDate >= last30Days)
            .GroupBy(e => e.ExpenseDate.Date)
            .Select(g => new DailyTotal { Date = g.Key, Total = g.Sum(e => e.Amount) })
            .OrderBy(d => d.Date)
            .ToList();

        var monthlyTotals = allExpenses
            .GroupBy(e => e.ExpenseDate.ToString("MMM yyyy"))
            .ToDictionary(g => g.Key, g => g.Sum(e => e.Amount));

        return new DashboardViewModel
        {
            TotalThisMonth = thisMonthExpenses.Sum(e => e.Amount),
            TotalThisWeek = thisWeekExpenses.Sum(e => e.Amount),
            TotalToday = todayExpenses.Sum(e => e.Amount),
            TotalAllTime = allExpenses.Sum(e => e.Amount),
            ExpenseCountThisMonth = thisMonthExpenses.Count,
            RecentExpenses = allExpenses.OrderByDescending(e => e.ExpenseDate).Take(10).ToList(),
            CategorySummaries = categoryTotals,
            DailyTotals = dailyTotals,
            MonthlyTotals = monthlyTotals
        };
    }

    public async Task<IEnumerable<Expense>> GetExpensesByDateRangeAsync(DateTime start, DateTime end)
    {
        return await _context.Expenses
            .Include(e => e.Category)
            .Where(e => e.ExpenseDate >= start && e.ExpenseDate <= end)
            .OrderByDescending(e => e.ExpenseDate)
            .ToListAsync();
    }
}
