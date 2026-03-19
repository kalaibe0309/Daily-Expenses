using DailyExpenses.Services;
using Microsoft.AspNetCore.Mvc;

namespace DailyExpenses.Controllers;

public class HomeController : Controller
{
    private readonly IExpenseService _expenseService;

    public HomeController(IExpenseService expenseService)
    {
        _expenseService = expenseService;
    }

    public async Task<IActionResult> Index()
    {
        var dashboard = await _expenseService.GetDashboardDataAsync();
        return View(dashboard);
    }
}
