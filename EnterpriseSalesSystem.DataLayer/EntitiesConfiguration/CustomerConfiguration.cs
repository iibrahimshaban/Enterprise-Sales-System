namespace EnterpriseSalesSystem.DataLayer.EntitiesConfiguration;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.HasKey(c => c.ID);

        builder.Property(c => c.Name)
               .IsRequired()
               .HasMaxLength(255);

        builder.Property(c => c.LastName)
               .IsRequired()
               .HasMaxLength(255);

        builder.Property(c => c.FirstName)
               .IsRequired()
               .HasMaxLength(255);

        builder.Property(c => c.Phone)
               .IsRequired()
               .HasMaxLength(255);

        builder.Property(c => c.Address1)
               .IsRequired()
               .HasMaxLength(255);

        builder.Property(c => c.Address2)
               .HasMaxLength(255);

        builder.Property(c => c.City)
               .IsRequired()
               .HasMaxLength(255);

        builder.Property(c => c.State)
               .HasMaxLength(255);

        builder.Property(c => c.Country)
               .IsRequired()
               .HasMaxLength(255);

        builder.Property(c => c.CreditLimit)
               .HasColumnType("numeric(19,0)");

        // Customer → SalesRep Employee (optional FK)
        builder.HasOne(c => c.SalesRep)
               .WithMany(e => e.Customers)
               .HasForeignKey(c => c.SalesRepEmployeeNum)
               .IsRequired(false)
               .OnDelete(DeleteBehavior.SetNull);
    }
}
