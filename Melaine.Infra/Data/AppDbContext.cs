using Microsoft.EntityFrameworkCore;
using Melaine.Domain.Entities;

namespace Melaine.Infra.Data;

public class AppDbContext : DbContext
{
    public DbSet<Customer> Customers => Set<Customer>();

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureCustomer(modelBuilder);
    }

    private void ConfigureCustomer(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Customer>();

        entity.ToTable("Customers");

        entity.HasKey(c => c.Id);

        entity.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(120);

        entity.Property(c => c.Email)
            .IsRequired()
            .HasMaxLength(150);

        entity.Property(c => c.Phone)
            .IsRequired()
            .HasMaxLength(11);

        entity.Property(c => c.ZipCode)
            .IsRequired()
            .HasMaxLength(8);

        entity.Property(c => c.Number)
            .IsRequired()
            .HasMaxLength(20);

        entity.Property(c => c.Complement)
            .HasMaxLength(60);

        entity.Property(c => c.State)
            .IsRequired()
            .HasMaxLength(2);

        entity.Property(c => c.CreatedAt)
            .IsRequired();

        entity.Property(c => c.UpdatedAt)
            .IsRequired();

        entity.HasIndex(c => c.Email)
            .IsUnique();

        entity.HasIndex(c => c.Phone)
            .IsUnique();

        entity.Property(c => c.Street)
            .HasMaxLength(150);

        entity.Property(c => c.District)
            .HasMaxLength(100);

        entity.Property(c => c.City)
            .HasMaxLength(100);
    }
}