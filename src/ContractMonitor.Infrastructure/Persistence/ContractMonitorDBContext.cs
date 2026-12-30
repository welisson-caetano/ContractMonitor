using ContractMonitor.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ContractMonitor.Infrastructure.Persistence;

public class ContractMonitorDbContext : DbContext
{
    public ContractMonitorDbContext(
        DbContextOptions<ContractMonitorDbContext> options)
        : base(options)
    {
    }

    public DbSet<Contract> Contracts => Set<Contract>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Contract>(entity =>
        {
            entity.ToTable("Contracts");

            entity.HasKey(c => c.Id);

            entity.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(c => c.Value)
                .HasPrecision(18, 2);

            entity.Property(c => c.StartDate)
                .IsRequired();

            entity.Property(c => c.EndDate)
                .IsRequired();

            entity.Ignore(c => c.Status);
            entity.Ignore(c => c.IsActive);

            entity.Property(c => c.CancellationReason)
                .HasMaxLength(500);
        });
    }
}