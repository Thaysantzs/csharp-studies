using System;
using System.Collections.Generic;

namespace DataAccess.Entities;

public partial class OrderTotalValue
{
    public int OrderId { get; set; }

    public string CustomerId { get; set; } = null!;

    public DateTime? OrderDate { get; set; }

    public decimal? TotalValue { get; set; }
}
