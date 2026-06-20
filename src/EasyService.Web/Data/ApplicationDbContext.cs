using EasyService.Web.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EasyService.Web.Data;

public class ApplicationDbContext : IdentityDbContext<AppUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<Company> Companies => Set<Company>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<RepairOrder> RepairOrders => Set<RepairOrder>();
    public DbSet<RepairStage> RepairStages => Set<RepairStage>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Company
        builder.Entity<Company>(e =>
        {
            e.HasIndex(c => c.Inn).IsUnique().HasFilter("[Inn] IS NOT NULL");
        });

        // AppUser → Company
        builder.Entity<AppUser>()
            .HasOne(u => u.Company)
            .WithMany(c => c.Users)
            .HasForeignKey(u => u.CompanyId)
            .OnDelete(DeleteBehavior.SetNull);

        // AppUser → Client (1:1)
        builder.Entity<AppUser>()
            .HasOne(u => u.Client)
            .WithOne(c => c.User)
            .HasForeignKey<AppUser>(u => u.ClientId)
            .OnDelete(DeleteBehavior.SetNull);

        // RepairOrder → Company
        builder.Entity<RepairOrder>()
            .HasOne(o => o.Company)
            .WithMany(c => c.RepairOrders)
            .HasForeignKey(o => o.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        // RepairOrder → Client
        builder.Entity<RepairOrder>()
            .HasOne(o => o.Client)
            .WithMany(c => c.RepairOrders)
            .HasForeignKey(o => o.ClientId)
            .OnDelete(DeleteBehavior.Restrict);

        // RepairOrder → AssignedUser
        builder.Entity<RepairOrder>()
            .HasOne(o => o.AssignedUser)
            .WithMany()
            .HasForeignKey(o => o.AssignedUserId)
            .OnDelete(DeleteBehavior.SetNull);

        // RepairStage → RepairOrder
        builder.Entity<RepairStage>()
            .HasOne(s => s.RepairOrder)
            .WithMany(o => o.Stages)
            .HasForeignKey(s => s.RepairOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        // RepairStage → CreatedByUser
        builder.Entity<RepairStage>()
            .HasOne(s => s.CreatedByUser)
            .WithMany()
            .HasForeignKey(s => s.CreatedByUserId)
            .OnDelete(DeleteBehavior.SetNull);

        // Decimal precision
        builder.Entity<RepairOrder>()
            .Property(o => o.EstimatedCost).HasPrecision(18, 2);
        builder.Entity<RepairOrder>()
            .Property(o => o.ActualCost).HasPrecision(18, 2);
    }
}
