using System.ComponentModel.DataAnnotations;

namespace DailyExpenses.Models;

public class Category
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Category name is required.")]
    [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
    [Display(Name = "Category Name")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [Display(Name = "Icon (CSS class)")]
    public string? Icon { get; set; } = "bi bi-tag";

    [Display(Name = "Color")]
    public string Color { get; set; } = "#6c757d";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Expense> Expenses { get; set; } = new List<Expense>();
}
