using Microsoft.EntityFrameworkCore;
using SohoTavern.Api.Models;

namespace SohoTavern.Api.Data;

public class AppDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Checklist> Checklists { get; set; }
    public DbSet<OpeningCheck> OpeningChecks { get; set; }
    public DbSet<ClosingCheck> ClosingChecks { get; set; }
    public DbSet<DishwasherEntry> Dishwasher { get; set; }
    public DbSet<FridgeEntry> Fridges { get; set; }
    public DbSet<FridgeReading> FridgeReadings { get; set; }
    public DbSet<DeliveryEntry> Deliveries { get; set; }
    public DbSet<CookingEntry> Cooking { get; set; }
    public DbSet<WastageEntry> Wastage { get; set; }
    public DbSet<IncidentEntry> Incidents { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(e => e.Email)
                .HasConversion(v => v.ToLowerInvariant(), v => v);

            entity.Property(e => e.Role)
                .HasConversion<string>()
                .HasDefaultValue(UserRole.Observer);

            entity.HasIndex(e => e.Email)
                .IsUnique()
                .HasDatabaseName("ix_users_email");

            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("NOW()");
        });

        modelBuilder.Entity<Checklist>(entity =>
        {
            entity.HasIndex(e => new { e.Date, e.CreatedBy })
                .IsUnique()
                .HasDatabaseName("ix_checklists_date_created_by");

            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("NOW()");

            entity.HasMany(e => e.OpeningChecks)
                .WithOne(e => e.Checklist)
                .HasForeignKey(e => e.ChecklistId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.ClosingChecks)
                .WithOne(e => e.Checklist)
                .HasForeignKey(e => e.ChecklistId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.Dishwasher)
                .WithOne(e => e.Checklist)
                .HasForeignKey(e => e.ChecklistId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.Fridges)
                .WithOne(e => e.Checklist)
                .HasForeignKey(e => e.ChecklistId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.Deliveries)
                .WithOne(e => e.Checklist)
                .HasForeignKey(e => e.ChecklistId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.Cooking)
                .WithOne(e => e.Checklist)
                .HasForeignKey(e => e.ChecklistId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.Wastage)
                .WithOne(e => e.Checklist)
                .HasForeignKey(e => e.ChecklistId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.Incidents)
                .WithOne(e => e.Checklist)
                .HasForeignKey(e => e.ChecklistId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<FridgeEntry>()
            .HasMany(e => e.Readings)
            .WithOne(e => e.FridgeEntry)
            .HasForeignKey(e => e.FridgeEntryId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}