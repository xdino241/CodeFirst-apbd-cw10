using CodeFirstt.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CodeFirstt.Configuration;

public class ComponentManufactureConfiguration : IEntityTypeConfiguration<ComponentManufacture>
{
    public void Configure(EntityTypeBuilder<ComponentManufacture> builder)
    {
        builder.HasKey(cm => cm.Id);
        builder.Property(cm => cm.Abbreviation).HasMaxLength(30);
        builder.Property(cm => cm.FullName).HasMaxLength(300);
            
        builder.HasMany(cm => cm.Components)
            .WithOne()
            .HasForeignKey(c => c.ComponentManufacturersId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.ToTable("ComponentManufacturers");
        builder.HasData(new List<ComponentManufacture>
        {
            new ComponentManufacture { Id = 1, Abbreviation = "AMD", FullName = "Advanced Micro Devices", FoundationDate = new DateOnly(1969, 5, 1) },
            new ComponentManufacture { Id = 2, Abbreviation = "NV", FullName = "NVIDIA Corporation", FoundationDate = new DateOnly(1993, 4, 5) },
            new ComponentManufacture { Id = 3, Abbreviation = "COR", FullName = "Corsair Gaming Inc.", FoundationDate = new DateOnly(1994, 1, 1) },
            new ComponentManufacture { Id = 4, Abbreviation = "INTEL", FullName = "Intel Corporation", FoundationDate = new DateOnly(1968, 7, 18) }
        });
    }
}