using System;
using System.Collections.Generic;

namespace DAL.EF.Tables;

public partial class Application
{
    public int Id { get; set; }

    public int JobId { get; set; }

    public int WorkerId { get; set; }

    public decimal BidAmount { get; set; }

    public string? CoverLetter { get; set; }

    public int Status { get; set; }

    public DateTime AppliedAt { get; set; }

    public virtual Job Job { get; set; } = null!;

    public virtual User Worker { get; set; } = null!;
}
