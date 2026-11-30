using forgotten_mines.models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();

app.MapRazorPages();

// Mock API Endpoint
app.MapGet("/api/users", () =>
{
    var users = new List<User>
    {
        new User
        {
            Id = 1,
            Name = "Ahmed Mohamed",
            Email = "ahmed@example.com",
            Role = "Admin"
        },
        new User
        {
            Id = 2,
            Name = "Sara Ali",
            Email = "sara@example.com",
            Role = "Developer"
        },
        new User
        {
            Id = 3,
            Name = "Omar Hassan",
            Email = "omar@example.com",
            Role = "Tester"
        }
    };

    return Results.Ok(users);
});

app.Run();