using System;
using System.Collections.Generic;

namespace Server.Models;

public partial class Ticker
{
    public string TickerId { get; set; } = null!;

    public virtual ICollection<Price> Prices { get; set; } = new List<Price>();
}
