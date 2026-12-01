using ExpensesApp.Models;

public class Expense{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

     public decimal Amount { get; set; }
    public DateTime ExpenseDate { get; set; } = DateTime.UtcNow;
    public string? Notes { get; set; }

     public int CategoryId { get; set; }
    public Category? Category { get; set; }

     public int UserId { get; set; }
    public User? User { get; set; }
}