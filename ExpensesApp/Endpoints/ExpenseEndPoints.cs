

using ExpensesApp.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

public record CreateExpenseRequest(
    string Title,
    decimal Amount,
    DateTime? ExpenseDate,
    string? Notes,
    int CategoryId,
    int UserId
);

public static class ExpenseEndPoints
{
    public static void MapExpenseEndPoint(this WebApplication app)
    {
        var group = app.MapGroup("/expense");

        group.MapGet("/", async (AppDbContext db) =>
        {
            try
            {
                var expense = await db.Expenses.Include(e => e.Category).Include(u => u.User)
                    .Select(e => new
                    {
                        e.Id,
                        e.Title,
                        e.Amount,
                        e.ExpenseDate,
                        e.Notes,
                        e.CategoryId,
                        CategoryName = e.Category != null ? e.Category.Name : null,
                        e.UserId,
                        UserName = e.User != null ? e.User.FullName : null
                    }).ToListAsync();

                if (expense.Count == 0)
                {
                    return Results.Ok("No expense yet");
                }

                return Results.Ok(expense);
            }
            catch (Exception)
            {
                return Results.Problem("Could not get results");
            }
        });


        group.MapPost("/", async (AppDbContext db, int id, CreateExpenseRequest request) =>
        {
            if (string.IsNullOrWhiteSpace(request.Title))
            {
                return Results.BadRequest("Title is Required");
            }

            if (request.Amount <= 0)
            {
                return Results.BadRequest("Amount must be greater than zero");
            }

            var categoryExsist = await db.Categories.AnyAsync(i => i.Id == request.CategoryId);

            if (!categoryExsist)
            {
                return Results.BadRequest("Category does't exsist");
            }

            var userExsist = await db.Users.AnyAsync(u => u.Id == request.UserId);
            if (!userExsist)
            {
                return Results.BadRequest("User does't exsisy");
            }

            try
            {
                var expense = new Expense
                {
                    Title = request.Title.Trim(),
                    Amount = request.Amount,
                    ExpenseDate = request.ExpenseDate ?? DateTime.UtcNow,
                    Notes = request.Notes?.Trim(),
                    CategoryId = request.CategoryId,
                    UserId = request.UserId
                };

                db.Expenses.Add(expense);
                await db.SaveChangesAsync();
                return Results.Created($"/expenses/{expense.Id}", new
                {
                    expense.Id,
                    expense.Title,
                    expense.Amount,
                    expense.ExpenseDate,
                    expense.Notes,
                    expense.CategoryId,
                    expense.UserId
                });
            }
            catch (DbUpdateException)
            {
                return Results.Conflict("Expense already exists or invalid database data.");
            }
            catch (Exception)
            {
                return Results.Problem("Could not able to create expense");
            }
        });

        group.MapPut("/{id:int}", async (AppDbContext db, int id, CreateExpenseRequest request) =>
        {
            if (string.IsNullOrWhiteSpace(request.Title))
            {
                return Results.BadRequest("Title is required.");
            }

            if (request.Amount <= 0)
            {
                return Results.BadRequest("Amount must be greater than 0.");
            }

            var expense = await db.Expenses.FindAsync(id);
            if (expense is null)
            {
                return Results.NotFound($"Expense with id {id} not found.");
            }

            var categoryExists = await db.Categories.AnyAsync(c => c.Id == request.CategoryId);
            if (!categoryExists)
            {
                return Results.BadRequest($"Category with id {request.CategoryId} does not exist.");
            }

            var userExists = await db.Users.AnyAsync(u => u.Id == request.UserId);
            if (!userExists)
            {
                return Results.BadRequest($"User with id {request.UserId} does not exist.");
            }

            try
            {
                expense.Title = request.Title.Trim();
                expense.Amount = request.Amount;
                expense.ExpenseDate = request.ExpenseDate ?? expense.ExpenseDate;
                expense.Notes = request.Notes?.Trim();
                expense.CategoryId = request.CategoryId;
                expense.UserId = request.UserId;

                await db.SaveChangesAsync();

                return Results.Ok(new
                {
                    expense.Id,
                    expense.Title,
                    expense.Amount,
                    expense.ExpenseDate,
                    expense.Notes,
                    expense.CategoryId,
                    expense.UserId
                });
            }
            catch (DbUpdateException)
            {
                return Results.Conflict("Could not update expense due to database constraint.");
            }
            catch (Exception)
            {
                return Results.Problem("Could not update expense right now.");
            }
        });

        group.MapDelete("/{id:int}", async (AppDbContext db, int id) =>
        {
            var expense = await db.Expenses.FindAsync(id);
            if (expense is null)
            {
                return Results.NotFound($"Expense with id {id} not found.");
            }

            try
            {
                db.Expenses.Remove(expense);
                await db.SaveChangesAsync();
                return Results.NoContent();
            }
            catch (Exception)
            {
                return Results.Problem("Could not delete expense right now.");
            }
        });
    }
}