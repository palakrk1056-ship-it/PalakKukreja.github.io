using System.ComponentModel.DataAnnotations;

namespace DeveloperPortfolio.Models;

public class Project
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(500)]
    public string Summary { get; set; } = string.Empty;

    [Required, StringLength(250)]
    public string Technologies { get; set; } = string.Empty;

    [Url, StringLength(300)]
    public string? GitHubUrl { get; set; }

    [Url, StringLength(300)]
    public string? LiveUrl { get; set; }

    public int SortOrder { get; set; }
}
