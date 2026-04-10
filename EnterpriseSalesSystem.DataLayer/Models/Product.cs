using System;
using System.Collections.Generic;
using System.Text;

namespace EnterpriseSalesSystem.DataLayer.Models;

public class Product
{
    public string Code { get; set; }
    public int ProductLineID { get; set; }
    public string Name { get; set; }
    public int Scale { get; set; }
    public string Vendor { get; set; }
    public string? PdtDescription { get; set; }
    public int QtyInStock { get; set; }
    public decimal BuyPrice { get; set; }
    public string MSRP { get; set; }

    // Navigation
    public ProductLine ProductLine { get; set; }
    public ICollection<OrderProduct> OrderProducts { get; set; } = new List<OrderProduct>();
}
