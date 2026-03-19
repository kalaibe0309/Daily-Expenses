using DailyExpenses.Models;
using DailyExpenses.ViewModels;

namespace DailyExpenses.Services;

public interface IExpenseService
{
    Task<IEnumerable<Expense>> GetAllAsync(ExpenseFilterViewModel? filter = null);
    Task<Expense?> GetByIdAsync(int id);
    Task<Expense> CreateAsync(Expense expense);
    Task<Expense> UpdateAsync(Expense expense);
    Task DeleteAsync(int id);
    Task<DashboardViewModel> GetDashboardDataAsync();
    Task<IEnumerable<Expense>> GetExpensesByDateRangeAsync(DateTime start, DateTime end);
}
