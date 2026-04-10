namespace EnterpriseSalesSystem.DataLayer.EntitiesConfiguration;

public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {

        builder.HasKey(e => e.ID);

        builder.Property(e => e.LastName)
               .IsRequired()
               .HasMaxLength(255);

        builder.Property(e => e.FirstName)
               .IsRequired()
               .HasMaxLength(255);

        builder.Property(e => e.Extension)
               .IsRequired()
               .HasMaxLength(255);

        builder.Property(e => e.Email)
               .IsRequired()
               .HasMaxLength(255);

        builder.Property(e => e.JobTitle)
               .IsRequired()
               .HasMaxLength(100);

        // Employee → Office (many employees in one office)
        builder.HasOne(e => e.Office)
               .WithMany(o => o.Employees)
               .HasForeignKey(e => e.OfficeCode)
               .OnDelete(DeleteBehavior.Restrict);

        // Self-referencing: Employee → Manager (Employee)
        builder.HasOne(e => e.Manager)
               .WithMany(e => e.Subordinates)
               .HasForeignKey(e => e.ReportsTo)
               .IsRequired(false)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
