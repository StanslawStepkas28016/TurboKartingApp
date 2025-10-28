using GokartsApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GokartsApp.Infrastructure.Persistence.Configurations;

public class GokartEfConfig : IEntityTypeConfiguration<Gokart>
{
    public void Configure(
        EntityTypeBuilder<Gokart> builder
    )
    {
        builder
            .HasKey(g => g.IdGokart);

        builder
            .Property(g => g.Number)
            .IsRequired();

        builder
            .Property(g => g.HorsePower)
            .IsRequired();

        builder
            .Property(g => g.RideTime)
            .IsRequired();

        builder
            .Property(g => g.RideStartTime)
            .IsRequired();

        builder
            .Property(g => g.IsRiding)
            .IsRequired();

        builder
            .Property(g => g.AdditionalNote)
            .IsRequired();

        builder
            .HasIndex(g => new { g.AdditionalNote })
            .HasMethod("GIN")
            .IsTsVectorExpressionIndex("english");

        builder
            .ToTable("Gokart");
    }
}