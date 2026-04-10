using System;
using System.Collections.Generic;
using System.Text;

namespace EnterpriseSalesSystem.DataLayer.Models;

public class Office
{
    public int Code { get; set; }
    public string City { get; set; }
    public string Phone { get; set; }
    public string Address1 { get; set; }
    public string? Address2 { get; set; }
    public string? State { get; set; }
    public string Country { get; set; }
    public int PostalCode { get; set; }
    public string Territory { get; set; }

    // Navigation
    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
