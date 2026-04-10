using System;
using System.Collections.Generic;
using System.Text;

namespace EnterpriseSalesSystem.DataLayer.Models;

public class Employee
{
    public int ID { get; set; }
    public int OfficeCode { get; set; }
    public int? ReportsTo { get; set; }
    public string LastName { get; set; }
    public string FirstName { get; set; }
    public string Extension { get; set; }
    public string Email { get; set; }
    public string JobTitle { get; set; }

    // Navigation
    public Office Office { get; set; }

    // Self-referencing (manager)
    public Employee? Manager { get; set; }
    public ICollection<Employee> Subordinates { get; set; } = new List<Employee>();

    // Customers this employee manages
    public ICollection<Customer> Customers { get; set; } = new List<Customer>();
}
