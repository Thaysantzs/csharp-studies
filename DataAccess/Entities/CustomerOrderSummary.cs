using System;
using System.Collections.Generic;

namespace DataAccess.Entities;

public partial class CustomerOrderSummary
{
    public string CustomerId { get; set; } = null!;

    public string CompanyName { get; set; } = null!;

    public int? TotalOrders { get; set; }
}
