using Microsoft.EntityFrameworkCore;
using BookingApp.Models;

namespace BookingApp.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Appointment> Appointments { get; set; }
    public DbSet<Holiday> Holidays { get; set; }
    public DbSet<AgencyConfig> Configurations { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Configure any entity relationships or constraints here if needed
        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CustomerName).IsRequired();
            entity.Property(e => e.Phone).IsRequired();
        });

        modelBuilder.Entity<Holiday>(entity =>
        {
            entity.HasKey(e => e.Date);
        });

        modelBuilder.Entity<AgencyConfig>(entity =>
        {
            entity.HasKey(e => e.Id);
        });
    }
}