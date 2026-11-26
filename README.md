# Developer Portfolio - ASP.NET Core MVC

A responsive personal developer portfolio built with ASP.NET Core MVC (.NET 10), C#, Entity Framework Core, PostgreSQL and Bootstrap 5.

## Features
- Responsive home, about, skills, projects, education and contact sections
- Project records loaded from PostgreSQL
- Contact form with server-side model validation and antiforgery protection
- EF Core migrations
- Development-only database migration on application startup

## Requirements
- .NET 10 SDK
- PostgreSQL 16 or later
- Visual Studio 2026 or VS Code
- Optional: EF Core CLI (`dotnet tool install --global dotnet-ef --version 10.0.0`)

## Configure the database
Create a PostgreSQL database named `developer_portfolio`, then update the `PortfolioDb` connection string in `appsettings.json`, or provide it through an environment variable:

```powershell
$env:ConnectionStrings__PortfolioDb="Host=localhost;Port=5432;Database=developer_portfolio;Username=postgres;Password=YOUR_PASSWORD"
```

Never commit a real production password to source control.

## Run locally
```powershell
dotnet restore
dotnet tool install --global dotnet-ef --version 10.0.0
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```
Open the HTTPS URL printed by `dotnet run`.

In Development, the app applies existing migrations at startup. The first migration must be created with the commands above.

## Customize before publishing
Search the project for `YourName`, `Your City`, `you@example.com`, and `yourusername`.
Replace the sample project titles, descriptions, GitHub URLs, education details and social links.
Add your own profile photo under `wwwroot/images/` if desired and update the hero markup.

## Production deployment notes
- Set `ASPNETCORE_ENVIRONMENT=Production`.
- Set `ConnectionStrings__PortfolioDb` as a secure environment variable in the hosting provider.
- Run `dotnet ef database update` against the production database as a release step; do not rely on startup migrations in production.
- Publish with `dotnet publish -c Release -o publish`.
- Deploy the contents of `publish` to a .NET 10-compatible host.
- Configure HTTPS and restrict database network access to the application host.
- Configure backups and log retention for the database and application.

## Important
The sample contact form stores messages in the database. It does not email notifications. Add a trusted email provider and server-side configuration if email delivery is required. Add authentication and authorization before creating any admin CRUD pages.
