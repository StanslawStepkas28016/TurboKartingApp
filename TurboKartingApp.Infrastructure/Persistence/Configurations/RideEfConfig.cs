using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TurboKartingApp.Domain.Entities;

namespace TurboKartingApp.Infrastructure.Persistence.Configurations;

public class RideEfConfig : IEntityTypeConfiguration<Ride>
{
    public void Configure(
        EntityTypeBuilder<Ride> builder
    )
    {
        builder
            .HasKey(r => r.IdRide);

        builder
            .Property(r => r.RideTime)
            .IsRequired();

        builder
            .Property(r => r.RideStartTime)
            .IsRequired();

        builder
            .Property(r => r.HorsePowerPerRide)
            .IsRequired();

        builder
            .Property(r => r.EmployeeNote)
            .IsRequired();

        builder
            .HasIndex(g => new { EmployeeNoteIndex = g.EmployeeNote })
            .HasMethod("GIN")
            .IsTsVectorExpressionIndex("english");

        builder
            .Property(r => r.IdGokart)
            .IsRequired();

        builder
            .HasOne(r => r.Gokart)
            .WithMany(g => g.Rides)
            .HasForeignKey(r => r.IdGokart)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(r => r.RideStatus)
            .WithMany(rs => rs.Rides)
            .HasForeignKey(r => r.IdRideStatus)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .ToTable("Ride");
    }
}