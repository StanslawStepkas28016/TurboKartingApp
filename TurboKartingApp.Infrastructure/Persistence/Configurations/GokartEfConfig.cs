using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TurboKartingApp.Domain.Entities;

namespace TurboKartingApp.Infrastructure.Persistence.Configurations;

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
            .Property(g => g.MechanicalNote)
            .IsRequired();

        builder
            .HasIndex(g => new { MechanicalNoteIndex = g.MechanicalNote })
            .HasMethod("GIN")
            .IsTsVectorExpressionIndex("english");

        builder
            .HasOne(g => g.GokartStatus)
            .WithMany(s => s.Gokarts)
            .HasForeignKey(g => g.IdGokartStatus)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .ToTable("Gokart");
    }
}