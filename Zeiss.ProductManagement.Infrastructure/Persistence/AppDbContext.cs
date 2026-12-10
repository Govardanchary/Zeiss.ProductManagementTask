
using Microsoft.EntityFrameworkCore;
using Zeiss.ProductManagement.Domain.Entities;
using Zeiss.ProductManagement.Infrastructure.Persistence.Configurations;

namespace Zeiss.ProductManagement.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AppDbContext).Assembly);

        modelBuilder.HasSequence<int>("ProductIdSequence", "dbo")
            .StartsAt(100000)
            .IncrementsBy(1)
            .HasMin(100000)
            .HasMax(999999);

        modelBuilder.Entity<Product>()
            .Property(p => p.ProductId)
            .HasDefaultValueSql("NEXT VALUE FOR dbo.ProductIdSequence");
    }
}
