using GokartsApp.Domain.Entities;
using GokartsApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace GokartsApp.Infrastructure.Persistence.Contexts;

public class GokartsDbContext : DbContext
{
    public DbSet<Gokart> Gokarts { get; set; }

    public GokartsDbContext(
        DbContextOptions options
    ) : base(options)
    {
    }

    protected override void OnModelCreating(
        ModelBuilder modelBuilder
    )
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GokartsDbContext).Assembly);

        // Seed example data.
        Gokart g1 = Gokart.Create(1, 15, RideTimes.HalfHour, "Kid riding, attention please.");
        Gokart g2 = Gokart.Create(2, 25, RideTimes.OneHour, "None.");
        Gokart g3 = Gokart.Create(3, 5, RideTimes.OneHour, "None.");
        Gokart g4 = Gokart.Create(4, 5, RideTimes.HalfHour, "None.");
        Gokart g5 = Gokart.Create(5, 20, RideTimes.OneHour, "Experienced driver.");
        Gokart g6 = Gokart.Create(6, 10, RideTimes.HalfHour, "First time rider.");
        Gokart g7 = Gokart.Create(7, 25, RideTimes.OneHour, "Racing enthusiast.");
        Gokart g8 = Gokart.Create(8, 15, RideTimes.HalfHour, "Birthday party group.");
        Gokart g9 = Gokart.Create(9, 8, RideTimes.HalfHour, "Young teenager, cautious.");
        Gokart g10 = Gokart.Create(10, 22, RideTimes.OneHour, "None.");
        Gokart g11 = Gokart.Create(11, 18, RideTimes.HalfHour, "Corporate team building event.");
        Gokart g12 = Gokart.Create(12, 12, RideTimes.OneHour, "Tourist, needs track explanation.");
        Gokart g13 = Gokart.Create(13, 25, RideTimes.OneHour, "Regular customer.");
        Gokart g14 = Gokart.Create(14, 7, RideTimes.HalfHour, "Special needs accommodation required.");
        Gokart g15 = Gokart.Create(15, 20, RideTimes.OneHour, "Photography permitted.");
        Gokart g16 = Gokart.Create(16, 14, RideTimes.HalfHour, "None.");
        Gokart g17 = Gokart.Create(17, 25, RideTimes.OneHour, "VIP customer, priority service.");
        Gokart g18 = Gokart.Create(18, 16, RideTimes.HalfHour, "School field trip group.");
        Gokart g19 = Gokart.Create(19, 9, RideTimes.HalfHour, "Nervous rider, extra safety briefing.");

        g15.SetIsRiding(false);
        g16.SetIsRiding(false);
        g17.SetIsRiding(false);
        g18.SetIsRiding(false);
        g19.SetIsRiding(false);

        modelBuilder
            .Entity<Gokart>()
            .HasData(g1, g2, g3, g4, g5, g6, g7, g8, g9, g10, g11, g12, g13, g14, g15, g16, g17, g18, g19);
    }
}