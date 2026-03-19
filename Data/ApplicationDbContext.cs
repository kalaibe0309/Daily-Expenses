using DailyExpenses.Models;
using Microsoft.EntityFrameworkCore;

namespace DailyExpenses.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<Category> Categories { get; set; }
    public DbSet<Expense> Expenses { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed default categories
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Food & Dining", Description = "Restaurants, groceries, snacks", Icon = "bi bi-cup-hot", Color = "#FF6B6B", CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Category { Id = 2, Name = "Transportation", Description = "Fuel, public transport, taxi", Icon = "bi bi-car-front", Color = "#4ECDC4", CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Category { Id = 3, Name = "Shopping", Description = "Clothes, electronics, misc", Icon = "bi bi-bag", Color = "#45B7D1", CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Category { Id = 4, Name = "Entertainment", Description = "Movies, games, hobbies", Icon = "bi bi-controller", Color = "#96CEB4", CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Category { Id = 5, Name = "Healthcare", Description = "Medicines, doctor visits", Icon = "bi bi-heart-pulse", Color = "#FFEAA7", CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Category { Id = 6, Name = "Utilities", Description = "Electricity, water, internet", Icon = "bi bi-lightning", Color = "#DDA0DD", CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Category { Id = 7, Name = "Education", Description = "Books, courses, tuition", Icon = "bi bi-book", Color = "#98D8C8", CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Category { Id = 8, Name = "Others", Description = "Miscellaneous expenses", Icon = "bi bi-three-dots", Color = "#B8B8B8", CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
        );
    }
}
