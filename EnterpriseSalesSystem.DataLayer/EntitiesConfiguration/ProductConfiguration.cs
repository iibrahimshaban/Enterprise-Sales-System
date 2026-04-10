using System;
using System.Collections.Generic;
using System.Text;

namespace EnterpriseSalesSystem.DataLayer.EntitiesConfiguration;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {

        builder.HasKey(p => p.Code);

        builder.Property(p => p.Code)
               .IsRequired()
               .HasMaxLength(255)
               .ValueGeneratedNever();

        builder.Property(p => p.Name)
               .IsRequired()
               .HasMaxLength(255);

        builder.Property(p => p.Vendor)
               .IsRequired()
               .HasMaxLength(255);

        builder.Property(p => p.PdtDescription)
               .HasMaxLength(255);

        builder.Property(p => p.BuyPrice)
               .HasColumnType("numeric(19,0)");

        builder.Property(p => p.MSRP)
               .IsRequired()
               .HasMaxLength(255);

        // Product → ProductLine
        builder.HasOne(p => p.ProductLine)
               .WithMany(pl => pl.Products)
               .HasForeignKey(p => p.ProductLineID)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
