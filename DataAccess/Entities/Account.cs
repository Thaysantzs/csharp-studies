using System;
using System.Collections.Generic;

namespace DataAccess.Entities;

public partial class Account
{
    public int Id { get; set; }

    public int AccountNumber { get; set; }

    public decimal Balance { get; set; }
}
