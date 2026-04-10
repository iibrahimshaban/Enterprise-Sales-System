using System;
using System.Collections.Generic;
using System.Text;

namespace EnterpriseSalesSystem.DataLayer.EntitiesConfiguration;

public class ProductLineConfiguration : IEntityTypeConfiguration<ProductLine>
{
    public void Configure(EntityTypeBuilder<ProductLine> builder)
    {

        builder.HasKey(pl => pl.ID);

        builder.Property(pl => pl.DescInText)
               .HasMaxLength(255);

        builder.Property(pl => pl.DescInHTML)
               .HasMaxLength(255);

        builder.Property(pl => pl.Image)
               .HasMaxLength(100);
    }
}
