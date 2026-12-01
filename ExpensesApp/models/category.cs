namespace ExpensesApp.Models;

// Expense category table (jaise Food, Travel, Bills)
public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

     public List<Expense> Expenses { get; set; } = [];
}