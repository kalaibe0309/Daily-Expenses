using DailyExpenses.Models;
using DailyExpenses.Services;
using DailyExpenses.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DailyExpenses.Controllers;

public class ExpensesController : Controller
{
    private readonly IExpenseService _expenseService;
    private readonly ICategoryService _categoryService;

    public ExpensesController(IExpenseService expenseService, ICategoryService categoryService)
    {
        _expenseService = expenseService;
        _categoryService = categoryService;
    }

    public async Task<IActionResult> Index(ExpenseFilterViewModel filter)
    {
        var expenses = await _expenseService.GetAllAsync(filter);
        var categories = await _categoryService.GetAllAsync();

        ViewBag.Categories = new SelectList(categories, "Id", "Name");
        ViewBag.PaymentMethods = Enum.GetValues<PaymentMethod>()
            .Select(pm => new SelectListItem(pm.ToString(), pm.ToString()));
        ViewBag.Filter = filter;
        ViewBag.TotalAmount = expenses.Sum(e => e.Amount);

        return View(expenses);
    }

    public async Task<IActionResult> Details(int id)
    {
        var expense = await _expenseService.GetByIdAsync(id);
        if (expense == null) return NotFound();
        return View(expense);
    }

    public async Task<IActionResult> Create()
    {
        var vm = await BuildExpenseViewModelAsync(new Expense { ExpenseDate = DateTime.Today });
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Expense expense)
    {
        if (ModelState.IsValid)
        {
            await _expenseService.CreateAsync(expense);
            TempData["Success"] = "Expense added successfully!";
            return RedirectToAction(nameof(Index));
        }

        var vm = await BuildExpenseViewModelAsync(expense);
        return View(vm);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var expense = await _expenseService.GetByIdAsync(id);
        if (expense == null) return NotFound();

        var vm = await BuildExpenseViewModelAsync(expense);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Expense expense)
    {
        if (id != expense.Id) return BadRequest();

        if (ModelState.IsValid)
        {
            await _expenseService.UpdateAsync(expense);
            TempData["Success"] = "Expense updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        var vm = await BuildExpenseViewModelAsync(expense);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _expenseService.DeleteAsync(id);
        TempData["Success"] = "Expense deleted successfully!";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Report()
    {
        var start = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        var end = DateTime.Today;

        if (Request.Query.ContainsKey("start") && DateTime.TryParse(Request.Query["start"], out var s))
            start = s;
        if (Request.Query.ContainsKey("end") && DateTime.TryParse(Request.Query["end"], out var e))
            end = e;

        var expenses = await _expenseService.GetExpensesByDateRangeAsync(start, end);
        ViewBag.Start = start.ToString("yyyy-MM-dd");
        ViewBag.End = end.ToString("yyyy-MM-dd");
        ViewBag.Total = expenses.Sum(x => x.Amount);
        ViewBag.CategoryBreakdown = expenses
            .GroupBy(x => x.Category?.Name ?? "Unknown")
            .Select(g => new { Category = g.Key, Total = g.Sum(x => x.Amount), Count = g.Count() })
            .OrderByDescending(x => x.Total)
            .ToList();

        return View(expenses);
    }

    private async Task<ExpenseViewModel> BuildExpenseViewModelAsync(Expense expense)
    {
        var categories = await _categoryService.GetAllAsync();
        return new ExpenseViewModel
        {
            Expense = expense,
            Categories = categories.Select(c => new SelectListItem(c.Name, c.Id.ToString())),
            PaymentMethods = Enum.GetValues<PaymentMethod>()
                .Select(pm => new SelectListItem(pm.ToString(), pm.ToString()))
        };
    }
}
