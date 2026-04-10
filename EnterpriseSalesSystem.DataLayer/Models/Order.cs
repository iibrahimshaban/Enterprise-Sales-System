using System;
using System.Collections.Generic;
using System.Text;

namespace EnterpriseSalesSystem.DataLayer.Models;

public class Order
{
    public int ID { get; set; }
    public int CustomerID { get; set; }
    public DateTime OrderDate { get; set; }
    public DateTime RequiredDate { get; set; }
    public DateTime? ShippedDate { get; set; }
    public int Status { get; set; }
    public string? Comments { get; set; }

    // Navigation
    public Customer Customer { get; set; }
    public ICollection<OrderProduct> OrderProducts { get; set; } = new List<OrderProduct>();
}
