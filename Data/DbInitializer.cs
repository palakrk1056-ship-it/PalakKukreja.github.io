using DeveloperPortfolio.Models;
using Microsoft.EntityFrameworkCore;

namespace DeveloperPortfolio.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<PortfolioDbContext>();

        // For a learning project, apply migrations automatically at startup.
        // In production, prefer running `dotnet ef database update` as a deployment step.
        if (app.Environment.IsDevelopment())
            await db.Database.MigrateAsync();

        if (!await db.Projects.AnyAsync())
        {
            db.Projects.AddRange(
                new Project {
                    Title = "IT Support Ticket Management",
                    Summary = "A ticketing application for creating, assigning and tracking IT support requests.",
                    Technologies = "ASP.NET Core MVC, C#, EF Core, PostgreSQL, Bootstrap",
                    GitHubUrl = "https://github.com/palakrk1056-ship-it/IT_Support_Ticket_System",
                    SortOrder = 1
                },
                new Project {
                    Title = "portfolio",
                    Summary = "A portfolio design in the MVC architecture.",
                    Technologies = "ASP.Net MVC, EF Core, PostgreSQL, HTML, css, javascript",
                    GitHubUrl = "https://github.com/palakrk1056-ship-it/PalakKukreja.github.io",
                    SortOrder = 2
                },
                new Project {
                    Title = "Student Management System",
                    Summary = "An API is created and full-stack project is in CRUD operations perform.",
                    Technologies = "ASP.Net Web API, .Net core, React.js, ASP.Net MVC",
                    GitHubUrl = "https://github.com/palakrk1056-ship-it/Student_Management_System",
                    SortOrder = 3
                }
            );
            await db.SaveChangesAsync();
        }
    }
}
