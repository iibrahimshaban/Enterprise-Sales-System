using System;
using System.Collections.Generic;
using System.Text;

namespace EnterpriseSalesSystem.DataLayer.EntitiesConfiguration;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {

        builder.HasKey(o => o.ID);

        builder.Property(o => o.OrderDate)
               .IsRequired()
               .HasColumnType("date");

        builder.Property(o => o.RequiredDate)
               .IsRequired()
               .HasColumnType("date");

        builder.Property(o => o.ShippedDate)
               .HasColumnType("date");

        builder.Property(o => o.Comments)
               .HasMaxLength(255);

        // Order → Customer
        builder.HasOne(o => o.Customer)
               .WithMany(c => c.Orders)
               .HasForeignKey(o => o.CustomerID)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
