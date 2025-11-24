using Microsoft.EntityFrameworkCore;
using TurboKartingApp.Domain.Entities;
using TurboKartingApp.Domain.Enums;

namespace TurboKartingApp.Infrastructure.Persistence.Contexts;

public class TurboKartingAppDbContext : DbContext
{
    public DbSet<GokartStatus> GokartStatuses { get; set; }
    public DbSet<Gokart> Gokarts { get; set; }
    public DbSet<RideStatus> RideStatuses { get; set; }
    public DbSet<Ride> Rides { get; set; }

    public TurboKartingAppDbContext(
        DbContextOptions options
    ) : base(options)
    {
    }

    protected override void OnModelCreating(
        ModelBuilder modelBuilder
    )
    {
        // TODO: Remove "all" from searches.
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TurboKartingAppDbContext).Assembly);

        // Seed gokart statuses.
        GokartStatus gsAtService = GokartStatus.Create(GokartStatusNames.AtService);
        GokartStatus gsAvailable = GokartStatus.Create(GokartStatusNames.Available);

        modelBuilder
            .Entity<GokartStatus>()
            .HasData(gsAtService, gsAvailable);

        // Seed gokarts.
        Gokart g1 = Gokart.Create
        (
            1,
            22,
            "Minor dents on the bumper, but works, might need repairs in the future.",
            gsAvailable.IdGokartStatus
        );

        Gokart g2 = Gokart.Create
        (
            2,
            15,
            "All good.",
            gsAvailable.IdGokartStatus
        );

        Gokart g3 = Gokart.Create
        (
            3,
            10,
            "Broken bumper.",
            gsAtService.IdGokartStatus
        );

        Gokart g4 = Gokart.Create
        (
            4,
            25,
            "All good.",
            gsAvailable.IdGokartStatus
        );

        modelBuilder
            .Entity<Gokart>()
            .HasData(g1, g2, g3, g4);

        // Seed rides statues.
        RideStatus rsInProgress = RideStatus.Create(RideStatusNames.InProgress);
        RideStatus rsWaitingForFinish = RideStatus.Create(RideStatusNames.WaitingForFinish);
        RideStatus rsFinished = RideStatus.Create(RideStatusNames.Finished);

        modelBuilder
            .Entity<RideStatus>()
            .HasData(rsInProgress, rsWaitingForFinish, rsFinished);

        // Seed rides.
        Ride r1 = Ride.CreateWithDate
        (
            RideTimes.OneHour,
            new DateTime(2025, 11, 27, 12, 35, 0, DateTimeKind.Utc),
            "Pay attention, reckless driver.",
            g1.IdGokart,
            rsInProgress.IdRideStatus
        );

        Ride r2 = Ride.CreateWithDate
        (
            RideTimes.HalfHour,
            new DateTime(2025, 11, 27, 13, 45, 0, DateTimeKind.Utc),
            "Old man driving.",
            g2.IdGokart,
            rsFinished.IdRideStatus
        );

        Ride r3 = Ride.CreateWithDate
        (
            RideTimes.HalfHour,
            new DateTime(2025, 11, 27, 15, 22, 0, DateTimeKind.Utc),
            "Kid driving.",
            g2.IdGokart,
            rsFinished.IdRideStatus
        );

        Ride r4 = Ride.CreateWithDate
        (
            RideTimes.HalfHour,
            new DateTime(2025, 11, 27, 16, 33, 0, DateTimeKind.Utc),
            "Pregnat women driving.",
            g3.IdGokart,
            rsFinished.IdRideStatus
        );

        Ride r5 = Ride.CreateWithDate
        (
            RideTimes.HalfHour,
            new DateTime(2025, 11, 28, 23, 30, 0, DateTimeKind.Utc),
            "None.",
            g4.IdGokart,
            rsFinished.IdRideStatus
        );

        modelBuilder
            .Entity<Ride>()
            .HasData(r1, r2, r3, r4, r5);
    }
}