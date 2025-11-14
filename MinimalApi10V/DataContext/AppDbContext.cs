using Microsoft.EntityFrameworkCore;
using MinimalApi10V.Entities;

namespace MinimalApi10V.DataContext;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Employee> Employees => Set<Employee>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var e = modelBuilder.Entity<Employee>();
        e.HasKey(x => x.Id);
        e.Property(x => x.FirstName).HasMaxLength(100).IsRequired();
        e.Property(x => x.LastName).HasMaxLength(100).IsRequired();
        e.Property(x => x.Email).HasMaxLength(200).IsRequired();
        e.HasIndex(x => x.Email).IsUnique(); // important for lookups
        e.Property(x => x.Salary).HasColumnType("decimal(18,2)");
    }
}
