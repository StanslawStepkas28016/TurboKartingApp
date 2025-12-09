using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TurboKartingApp.Domain.Entities;

namespace TurboKartingApp.Infrastructure.Persistence.Configurations;

public class RideStatusEfConfig : IEntityTypeConfiguration<RideStatus>
{
    public void Configure(
        EntityTypeBuilder<RideStatus> builder
    )
    {
        builder
            .HasKey(rs => rs.IdRideStatus);
        
        builder
            .Property(rs => rs.Name)
            .IsRequired();

        builder
            .ToTable("RideStatus");
    }
}