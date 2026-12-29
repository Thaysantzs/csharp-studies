using System;
using System.Collections.Generic;

namespace DataAccess.Entities;

public partial class ProductDetail
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public decimal? UnitPrice { get; set; }

    public short? UnitsInStock { get; set; }

    public string CategoryName { get; set; } = null!;
}
