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
            "Good tires.",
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
            "Broken gearbox.",
            gsAtService.IdGokartStatus
        );

        Gokart g5 = Gokart.Create
        (
            5,
            13,
            "Will need repairs soon.",
            gsAvailable.IdGokartStatus
        );

        Gokart g6 = Gokart.Create
        (
            6,
            25,
            "Everything good.",
            gsAvailable.IdGokartStatus
        );

        Gokart g7 = Gokart.Create
        (
            7,
            13,
            "Bumper fixed recently, otherwise good.",
            gsAvailable.IdGokartStatus
        );

        Gokart g8 = Gokart.Create
        (
            8,
            13,
            "None.",
            gsAvailable.IdGokartStatus
        );

        Gokart g9 = Gokart.Create
        (
            9,
            13,
            "None.",
            gsAvailable.IdGokartStatus
        );

        Gokart g10 = Gokart.Create
        (
            10,
            13,
            "New gokart from factory.",
            gsAvailable.IdGokartStatus
        );

        modelBuilder
            .Entity<Gokart>()
            .HasData(g1, g2, g3, g4, g5, g6, g7, g8, g9, g10);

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
            12,
            "Pay attention, reckless driver.",
            g1.IdGokart,
            rsFinished.IdRideStatus
        );

        Ride r2 = Ride.CreateWithDate
        (
            RideTimes.HalfHour,
            new DateTime(2025, 11, 27, 13, 45, 0, DateTimeKind.Utc),
            15,
            "Old man driving.",
            g2.IdGokart,
            rsFinished.IdRideStatus
        );

        Ride r3 = Ride.CreateWithDate
        (
            RideTimes.HalfHour,
            new DateTime(2025, 11, 27, 15, 22, 0, DateTimeKind.Utc),
            17,
            "Kid driving.",
            g3.IdGokart,
            rsFinished.IdRideStatus
        );

        Ride r4 = Ride.CreateWithDate
        (
            RideTimes.HalfHour,
            new DateTime(2025, 11, 27, 16, 33, 0, DateTimeKind.Utc),
            11,
            "Pregnat women driving.",
            g4.IdGokart,
            rsFinished.IdRideStatus
        );

        Ride r5 = Ride.CreateWithDate
        (
            RideTimes.HalfHour,
            new DateTime(2025, 11, 28, 23, 30, 0, DateTimeKind.Utc),
            5,
            "None.",
            g5.IdGokart,
            rsFinished.IdRideStatus
        );

        Ride r6 = Ride.CreateWithDate
        (
            RideTimes.OneHour,
            new DateTime(2025, 11, 27, 15, 33, 0, DateTimeKind.Utc),
            7,
            "None.",
            g6.IdGokart,
            rsFinished.IdRideStatus
        );

        Ride r7 = Ride.CreateWithDate
        (
            RideTimes.HalfHour,
            new DateTime(2025, 11, 27, 13, 45, 0, DateTimeKind.Utc),
            12,
            "None.",
            g7.IdGokart,
            rsFinished.IdRideStatus
        );

        Ride r8 = Ride.CreateWithDate
        (
            RideTimes.HalfHour,
            new DateTime(2025, 11, 27, 15, 22, 0, DateTimeKind.Utc),
            15,
            "Reckless driver.",
            g8.IdGokart,
            rsFinished.IdRideStatus
        );

        Ride r9 = Ride.CreateWithDate
        (
            RideTimes.HalfHour,
            new DateTime(2025, 11, 27, 16, 33, 0, DateTimeKind.Utc),
            15,
            "Destroyed barriers, reckless driver.",
            g9.IdGokart,
            rsFinished.IdRideStatus
        );

        Ride r10 = Ride.CreateWithDate
        (
            RideTimes.HalfHour,
            new DateTime(2025, 11, 28, 23, 30, 0, DateTimeKind.Utc),
            15,
            "None.",
            g10.IdGokart,
            rsFinished.IdRideStatus
        );

        modelBuilder
            .Entity<Ride>()
            .HasData(r1, r2, r3, r4, r5, r6, r7, r8, r9, r10);
    }
}