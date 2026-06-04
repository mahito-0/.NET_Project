using System;
using System.Collections.Generic;

namespace DAL.EF.Tables;

public partial class Payment
{
    public int Id { get; set; }

    public int JobId { get; set; }

    public decimal Amount { get; set; }

    public DateTime? PaymentDate { get; set; }

    public string? PaymentMethod { get; set; }

    public string? TransactionId { get; set; }

    public int? ClientId { get; set; }

    public int? WorkerId { get; set; }

    public virtual User? Client { get; set; }

    public virtual Job Job { get; set; } = null!;

    public virtual User? Worker { get; set; }
}
