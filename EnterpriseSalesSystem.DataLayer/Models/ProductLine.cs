using System;
using System.Collections.Generic;
using System.Text;

namespace EnterpriseSalesSystem.DataLayer.Models;

public class ProductLine
{
    public int ID { get; set; }
    public string? DescInText { get; set; }
    public string? DescInHTML { get; set; }
    public string? Image { get; set; }

    // Navigation
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
