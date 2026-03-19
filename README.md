# Daily Expenses - ASP.NET Core MVC Application

A full-featured daily expense tracking web application built with ASP.NET Core 8 MVC, Entity Framework Core, and SQLite.

## Features

- **Dashboard** - Overview with spending summaries (today, week, month, all-time), interactive charts
- **Expense Management** - Full CRUD: add, edit, delete, view expenses
- **Categories** - Manage expense categories with custom colors and icons
- **Filtering & Search** - Filter by category, date range, payment method, search by title
- **Reports** - Date-range reports with category breakdowns and bar charts
- **Payment Methods** - Cash, Credit Card, Debit Card, Bank Transfer, UPI, Other
- **8 Default Categories** - Food, Transport, Shopping, Entertainment, Healthcare, Utilities, Education, Others

## Tech Stack

- **ASP.NET Core 8 MVC**
- **Entity Framework Core 8** with SQLite
- **Bootstrap 5.3** for responsive UI
- **Bootstrap Icons**
- **Chart.js 4** for interactive charts
- **Service Layer Pattern** (IExpenseService, ICategoryService)

## Getting Started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download)

### Run the Application

```bash
cd DailyExpenses
dotnet restore
dotnet run
```

Open http://localhost:5000 in your browser.

The database is created automatically on first run using EF Core migrations.

## Project Structure

```
DailyExpenses/
├── Controllers/
│   ├── HomeController.cs       # Dashboard
│   ├── ExpensesController.cs   # Expense CRUD + Reports
│   └── CategoriesController.cs # Category management
├── Data/
│   └── ApplicationDbContext.cs  # EF Core DbContext + seed data
├── Models/
│   ├── Expense.cs
│   └── Category.cs
├── Services/
│   ├── IExpenseService.cs / ExpenseService.cs
│   └── ICategoryService.cs / CategoryService.cs
├── ViewModels/
│   └── ExpenseViewModel.cs
├── Views/
│   ├── Home/Index.cshtml        # Dashboard
│   ├── Expenses/                # List, Create, Edit, Details, Report
│   ├── Categories/              # List, Create, Edit
│   └── Shared/_Layout.cshtml
├── Migrations/                  # EF Core migrations
└── wwwroot/css & js            # Static assets
```
