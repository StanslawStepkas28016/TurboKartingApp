using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TurboKartingApp.Domain.Entities;

namespace TurboKartingApp.Infrastructure.Persistence.Configurations;

public class GokartStatusEfConfig : IEntityTypeConfiguration<GokartStatus>
{
    public void Configure(
        EntityTypeBuilder<GokartStatus> builder
    )
    {
        builder
            .HasKey(s => s.IdGokartStatus);

        builder
            .Property(s => s.Name)
            .IsRequired();

        builder
            .ToTable("GokartStatus");
    }
}