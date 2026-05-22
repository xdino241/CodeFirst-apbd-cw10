using CodeFirstt.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CodeFirstt.Configuration;

public class PCConfiguration : IEntityTypeConfiguration<PC>
{
    public void Configure(EntityTypeBuilder<PC> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Name).HasMaxLength(50);
        builder.Property(p => p.Weight).HasColumnType("real");
        builder.Property(p => p.CreatedAt).HasColumnType("datetime");
            
        builder.ToTable("PCs");
        builder.HasData(new List<PC>
        {
            new PC { Id = 1, Name = "Gaming Beast X", Weight = 12.5f, Warranty = 36, CreatedAt = new DateTime(2026, 5, 8, 9, 0, 0), Stock = 5 },
            new PC { Id = 2, Name = "Office Mini Pro", Weight = 4.2f, Warranty = 24, CreatedAt = new DateTime(2026, 4, 15, 13, 30, 0), Stock = 12 },
            new PC { Id = 3, Name = "Home Media Center", Weight = 6.0f, Warranty = 24, CreatedAt = new DateTime(2026, 5, 20, 10, 0, 0), Stock = 8 }
        });

    }
}