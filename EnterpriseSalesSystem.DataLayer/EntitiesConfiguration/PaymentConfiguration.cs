using System;
using System.Collections.Generic;
using System.Text;

namespace EnterpriseSalesSystem.DataLayer.EntitiesConfiguration;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {

        // CheckNum is the PK (string, user-assigned)
        builder.HasKey(p => p.CheckNum);

        builder.Property(p => p.CheckNum)
               .IsRequired()
               .HasMaxLength(255)
               .ValueGeneratedNever();

        builder.Property(p => p.PaymentDate)
               .IsRequired()
               .HasColumnType("date");

        builder.Property(p => p.Amount)
               .IsRequired()
               .HasColumnType("numeric(19,0)");

        // Payment → Customer
        builder.HasOne(p => p.Customer)
               .WithMany(c => c.Payments)
               .HasForeignKey(p => p.CustomerID)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
