using System;
using System.Collections.Generic;
using System.Text;

namespace EnterpriseSalesSystem.DataLayer.EntitiesConfiguration;

public class OrderProductConfiguration : IEntityTypeConfiguration<OrderProduct>
{
    public void Configure(EntityTypeBuilder<OrderProduct> builder)
    {

        builder.HasKey(op => op.ID);

        builder.Property(op => op.Qty)
               .IsRequired();

        builder.Property(op => op.PriceEach)
               .IsRequired()
               .HasColumnType("numeric(19,0)");

        // OrderProduct → Order
        builder.HasOne(op => op.Order)
               .WithMany(o => o.OrderProducts)
               .HasForeignKey(op => op.OrderID)
               .OnDelete(DeleteBehavior.Cascade);  // delete order → delete its items

        // OrderProduct → Product
        builder.HasOne(op => op.Product)
               .WithMany(p => p.OrderProducts)
               .HasForeignKey(op => op.ProductCode)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
