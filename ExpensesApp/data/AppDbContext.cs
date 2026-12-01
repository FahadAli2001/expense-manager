using ExpensesApp.Models;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext

{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();

        modelBuilder.Entity<Category>().HasIndex(u => u.Name).IsUnique();

        modelBuilder.Entity<Expense>().Property(expense => expense.Amount).HasPrecision(18, 2);
    }
}
