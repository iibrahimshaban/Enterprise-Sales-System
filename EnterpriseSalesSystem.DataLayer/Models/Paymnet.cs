using System;
using System.Collections.Generic;
using System.Text;

namespace EnterpriseSalesSystem.DataLayer.Models;

public class Payment
{
    public string CheckNum { get; set; }
    public int CustomerID { get; set; }
    public DateTime PaymentDate { get; set; }
    public decimal Amount { get; set; }

    // Navigation
    public Customer Customer { get; set; }
}
