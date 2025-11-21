using Common.Models;
using LicenseService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LicenseService.Infrastructure.Data;

public class LicenseDbContext : DbContext
{
    private readonly ITenantContext _tenantContext;

    public LicenseDbContext(DbContextOptions<LicenseDbContext> options, ITenantContext tenantContext)
        : base(options)
    {
        _tenantContext = tenantContext;
    }

    public DbSet<License> Licenses { get; set; } = null!;
    public DbSet<LicenseType> LicenseTypes { get; set; } = null!;
    public DbSet<LicenseHistory> LicenseHistory { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure License entity
        modelBuilder.Entity<License>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.LicenseNumber).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Status).IsRequired();
            entity.HasIndex(e => e.TenantId);
            entity.HasIndex(e => e.LicenseNumber).IsUnique();
            entity.HasIndex(e => e.ExpiryDate);
            entity.HasIndex(e => e.Status);

            // Multi-tenancy: Global query filter
            entity.HasQueryFilter(e => e.TenantId == _tenantContext.TenantId);

            // Relationships
            entity.HasOne(e => e.LicenseType)
                .WithMany(lt => lt.Licenses)
                .HasForeignKey(e => e.LicenseTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(e => e.History)
                .WithOne(h => h.License)
                .HasForeignKey(h => h.LicenseId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure LicenseType entity
        modelBuilder.Entity<LicenseType>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Fee).HasColumnType("decimal(18,2)");
            entity.HasIndex(e => e.TenantId);

            // Multi-tenancy: Global query filter
            entity.HasQueryFilter(e => e.TenantId == _tenantContext.TenantId);
        });

        // Configure LicenseHistory entity
        modelBuilder.Entity<LicenseHistory>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Action).IsRequired().HasMaxLength(500);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(50);
            entity.HasIndex(e => e.LicenseId);
            entity.HasIndex(e => e.PerformedDate);
        });
    }

    public override int SaveChanges()
    {
        SetTenantId();
        return base.SaveChanges();
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SetTenantId();
        return await base.SaveChangesAsync(cancellationToken);
    }

    private void SetTenantId()
    {
        var entries = ChangeTracker.Entries()
            .Where(e => e.State == EntityState.Added && e.Entity is License || e.Entity is LicenseType);

        foreach (var entry in entries)
        {
            if (entry.Entity is License license)
            {
                if (license.TenantId == Guid.Empty)
                    license.TenantId = _tenantContext.TenantId;
            }
            else if (entry.Entity is LicenseType licenseType)
            {
                if (licenseType.TenantId == Guid.Empty)
                    licenseType.TenantId = _tenantContext.TenantId;
            }
        }
    }
}
