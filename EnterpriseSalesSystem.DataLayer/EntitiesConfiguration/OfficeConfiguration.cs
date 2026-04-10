using System;
using System.Collections.Generic;
using System.Text;

namespace EnterpriseSalesSystem.DataLayer.EntitiesConfiguration;

public class OfficeConfiguration : IEntityTypeConfiguration<Office>
{
    public void Configure(EntityTypeBuilder<Office> builder)
    { 
        builder.HasKey(o => o.Code);

        builder.Property(o => o.Code)
               .ValueGeneratedNever();          // Code is user-assigned, not auto-increment

        builder.Property(o => o.City)
               .IsRequired()
               .HasMaxLength(255);

        builder.Property(o => o.Phone)
               .IsRequired()
               .HasMaxLength(255);

        builder.Property(o => o.Address1)
               .IsRequired()
               .HasMaxLength(255);

        builder.Property(o => o.Address2)
               .HasMaxLength(255);

        builder.Property(o => o.State)
               .HasMaxLength(255);

        builder.Property(o => o.Country)
               .IsRequired()
               .HasMaxLength(255);

        builder.Property(o => o.Territory)
               .IsRequired()
               .HasMaxLength(200);
    }
}
