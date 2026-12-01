
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

public record CreateUserRequest(
    string FullName,
[Required]
    string Password,
    string Email
);

public static class UsersEndpoint
{
    public static void MapUserEndPoint(this WebApplication app)


    {
        var group = app.MapGroup("/user");

        group.MapGet("/", async (AppDbContext db) =>
        {
            var user = await db.Users.Select(u => new
            {
                Id = u.Id,
                u.FullName,
                u.Email,
                u.CreatedAt
            }).ToListAsync();
            if (user.Count == 0)
            {
                return Results.Ok("No users yet");
            }

            return Results.Ok(user);
        });

        group.MapPost("/",async(AppDbContext db,CreateUserRequest request)=>
        {
            if (string.IsNullOrWhiteSpace(request.FullName))
            {
                return Results.BadRequest("Full name is required"); 
            }

            if (string.IsNullOrWhiteSpace(request.Email))
            {
                return Results.BadRequest("email is required");
            }
            if (string.IsNullOrWhiteSpace(request.Password))
            {
                return Results.BadRequest("password is required");
            }

            var normalizeEmail = request.Email.Trim().ToLowerInvariant();
            var emailExsist = await db.Users.AnyAsync(u => u.Email == normalizeEmail);
            if (emailExsist)
            {
                return Results.Conflict("Email already exsist");
            }

            try
            {
                var user = new User


                {
                    FullName =  request.FullName.Trim(),
                    Email = request.Email.Trim(),
                    HashPass = request.Password,
                    CreatedAt = DateTime.UtcNow
                };
                db.Users.Add(user);
                await db.SaveChangesAsync();
                return Results.Created($"/users/{user.Id}", new
                {
                    user.Id,
                    user.FullName,
                    user.Email,
                    user.CreatedAt
                });
            }
            catch (DbUpdateException)
            {
                return Results.Conflict("Could not create user due to database constraint.");
            }
            catch (Exception)
            {
                return Results.Problem("Could not create user right now.");
            }

            return Results.Ok("");
        });


    }
}