using System.Diagnostics;
using DeveloperPortfolio.Data;
using DeveloperPortfolio.Models;
using DeveloperPortfolio.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DeveloperPortfolio.Controllers;

public class HomeController(
    PortfolioDbContext db,
    ILogger<HomeController> logger) : Controller
{
    public async Task<IActionResult> Index()
    {
        var projects = await db.Projects
            .AsNoTracking()
            .OrderBy(p => p.SortOrder)
            .ToListAsync();

        return View(new HomeViewModel { Projects = projects });
    }

    [HttpGet]
    public IActionResult Error()
    {
        ViewData["RequestId"] = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
        return View();
    }
}
