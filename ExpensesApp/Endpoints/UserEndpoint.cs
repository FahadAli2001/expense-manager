
using Microsoft.EntityFrameworkCore;

public record CreateUserRequest(
    string FullName,
    string HashPass,
    string Email
);

public static class UsersEndpoint
{
    public static void MapUserEndPoint(this WebApplication app)


    {
        var group = app.MapGroup("/user");

        group.MapGet("/", async (AppDbContext db) =>
        {
            var user =await db.Users.Select(u => new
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

        
    }
}