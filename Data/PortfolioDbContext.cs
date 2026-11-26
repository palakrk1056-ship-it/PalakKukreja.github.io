using DeveloperPortfolio.Models;
using Microsoft.EntityFrameworkCore;

namespace DeveloperPortfolio.Data;

public class PortfolioDbContext(DbContextOptions<PortfolioDbContext> options)
    : DbContext(options)
{
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Project>()
            .Property(p => p.Title).HasMaxLength(100).IsRequired();
        modelBuilder.Entity<Project>()
            .Property(p => p.Summary).HasMaxLength(500).IsRequired();
        modelBuilder.Entity<Project>()
            .Property(p => p.Technologies).HasMaxLength(250).IsRequired();
        modelBuilder.Entity<Project>()
            .Property(p => p.GitHubUrl).HasMaxLength(300);
        modelBuilder.Entity<Project>()
            .Property(p => p.LiveUrl).HasMaxLength(300);

        modelBuilder.Entity<ContactMessage>()
            .Property(m => m.Name).HasMaxLength(80).IsRequired();
        modelBuilder.Entity<ContactMessage>()
            .Property(m => m.Email).HasMaxLength(150).IsRequired();
        modelBuilder.Entity<ContactMessage>()
            .Property(m => m.Subject).HasMaxLength(150);
        modelBuilder.Entity<ContactMessage>()
            .Property(m => m.Message).HasMaxLength(3000).IsRequired();
    }
}
