using DeveloperPortfolio.Data;
using DeveloperPortfolio.Models;
using Microsoft.AspNetCore.Mvc;

namespace DeveloperPortfolio.Controllers;

public class ContactController(PortfolioDbContext db) : Controller
{
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Send(ContactMessage model)
    {
        if (!ModelState.IsValid)
        {
            TempData["ContactError"] = "Please check the form and enter valid details.";
            return RedirectToAction("Index", "Home", new { section = "contact" });
        }

        model.CreatedAtUtc = DateTime.UtcNow;
        db.ContactMessages.Add(model);
        await db.SaveChangesAsync();

        TempData["ContactSuccess"] = "Thank you! Your message has been received.";
        return RedirectToAction("Index", "Home", new { section = "contact" });
    }
}
