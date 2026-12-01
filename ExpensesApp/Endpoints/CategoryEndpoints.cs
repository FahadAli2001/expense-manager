using System.ComponentModel.DataAnnotations;
using ExpensesApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ExpensesApp.Endpoints;

public record CreateCategoryRequest(
    [Required] string Name);

public static class CategoryEndpoint
{
    public static void MapCategoryEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/categories");

        group.MapGet("/", (AppDbContext db) =>
        {
            try
            {
                var categories = db.Categories.ToList();
                if (categories.Count == 0)
                {
                    return Results.Ok("No results yet");
                }

                return Results.Ok(categories);
            }
            catch (Exception e)
            {
                return Results.BadRequest($"error  {e}");
            }
        });

        group.MapPost("/", async (AppDbContext db, CreateCategoryRequest request) =>
        {
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return Results.BadRequest("Category name is required");
            }

            try
            {
                var category = new Category
                {
                    Name = request.Name.Trim()
                };

                db.Categories.Add(category);
                await db.SaveChangesAsync();

                return Results.Created($"/categories/{category.Id}", new
                {
                    category.Id,
                    category.Name
                });
            }
            catch (DbUpdateException)
            {
                return Results.Conflict("Category already exists or invalid database data.");
            }
            catch (Exception)
            {
                return Results.Problem("Could not create category right now.");
            }
        });

        group.MapGet("/{id:int}", async (AppDbContext db, int id) =>
        {
            var category = await db.Categories.FindAsync(id);
            if (category is null)
            {
                return Results.NotFound($"Category with id {id} not found.");
            }

            return Results.Ok(new
            {
                category.Id,
                category.Name
            });
        });

        group.MapPut("/{id:int}", async (AppDbContext db, int id, CreateCategoryRequest request) =>

        {
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return Results.BadRequest("Name required");
            }

            try
            {
                var categories = await db.Categories.FindAsync(id);
                if (categories is null)
                {
                    return Results.NotFound($"Category with id {id} not found.");
                }

                categories.Name = request.Name.Trim();
                await db.SaveChangesAsync();

                return Results.Ok(new
                {
                    categories.Id,
                    categories.Name
                });
            }
            catch (DbUpdateException)
            {
                return Results.Conflict("Category name already exists or invalid database data.");
            }
            catch (Exception)
            {
                return Results.Problem("Could not update category right now.");
            }
        });

        group.MapDelete("/{id:int}", async (AppDbContext db, int id) =>
        {
            var category = await db.Categories.FindAsync(id);
            if (category is null)
            {
                return Results.NotFound("Category not found");
            }

            try
            {
                db.Categories.Remove(category);
                await db.SaveChangesAsync();
                return Results.Ok("Category Deleted");
            }
            catch (Exception)
            {
                return Results.Problem("Could not delete category right now.");
            }
        });
    }
}