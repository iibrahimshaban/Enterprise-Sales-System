using System;
using System.Collections.Generic;
using System.Text;

namespace EnterpriseSalesSystem.DataLayer.Models;

public class Customer
{
    public int ID { get; set; }
    public int? SalesRepEmployeeNum { get; set; }
    public string Name { get; set; }
    public string LastName { get; set; }
    public string FirstName { get; set; }
    public string Phone { get; set; }
    public string Address1 { get; set; }
    public string? Address2 { get; set; }
    public string City { get; set; }
    public string? State { get; set; }
    public int PostalCode { get; set; }
    public string Country { get; set; }
    public decimal CreditLimit { get; set; }

    // Navigation
    public Employee? SalesRep { get; set; }
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
