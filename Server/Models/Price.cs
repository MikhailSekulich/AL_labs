using System;
using System.Collections.Generic;

namespace Server.Models;

public partial class Price
{
    public int Id { get; set; }

    public string TickerId { get; set; } = null!;

    public double Price1 { get; set; }

    public DateOnly PriceDate { get; set; }

    public virtual Ticker Ticker { get; set; } = null!;
}
