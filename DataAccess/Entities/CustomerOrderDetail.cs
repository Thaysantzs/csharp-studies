using System;
using System.Collections.Generic;

namespace DataAccess.Entities;

public partial class CustomerOrderDetail
{
    public string CustomerId { get; set; } = null!;

    public string CustomerName { get; set; } = null!;

    public int OrderId { get; set; }

    public DateTime? OrderDate { get; set; }

    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public short Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal? TotalPrice { get; set; }

    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = null!;
}
