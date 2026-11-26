using DeveloperPortfolio.Models;

namespace DeveloperPortfolio.ViewModels;

public class HomeViewModel
{
    public IReadOnlyList<Project> Projects { get; init; } = [];
}
