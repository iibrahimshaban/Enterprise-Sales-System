using System;
using System.Collections.Generic;
using System.Text;

namespace EnterpriseSalesSystem.DataLayer.Models;

public class OrderProduct
{
    public int ID { get; set; }
    public int OrderID { get; set; }
    public string ProductCode { get; set; }
    public int Qty { get; set; }
    public decimal PriceEach { get; set; }

    // Navigation
    public Order Order { get; set; }
    public Product Product { get; set; }
}
