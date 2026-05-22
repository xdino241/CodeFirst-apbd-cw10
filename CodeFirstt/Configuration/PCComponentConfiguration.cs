using CodeFirstt.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CodeFirstt.Configuration;

public class PCComponentConfiguration : IEntityTypeConfiguration<PCComponent>
{
    public void Configure(EntityTypeBuilder<PCComponent> builder)
    {
        builder.HasKey(pc => new { pc.PcId, pc.ComponentCode });
        builder.Property(pc => pc.ComponentCode).HasColumnType("char(10)");

        builder.HasOne(pc => pc.pcs)
            .WithMany(p => p.PCComponents)
            .HasForeignKey(pc => pc.PcId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(pc => pc.Component)
            .WithMany(c => c.PCComponents)
            .HasForeignKey(pc => pc.ComponentCode)
            .OnDelete(DeleteBehavior.Cascade);

        builder.ToTable("PCComponents");
        builder.HasData(new List<PCComponent>
        {
            new PCComponent { PcId = 1, ComponentCode = "CPU0000001", Amount = 1 },
            new PCComponent { PcId = 1, ComponentCode = "GPU0000001", Amount = 1 },
            new PCComponent { PcId = 1, ComponentCode = "RAM0000001", Amount = 2 },
            new PCComponent { PcId = 2, ComponentCode = "CPU0000002", Amount = 1 }
        });
    }
}