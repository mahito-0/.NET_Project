using System;
using System.Collections.Generic;

namespace DAL.EF.Tables;

public partial class Review
{
    public int Id { get; set; }

    public int JobId { get; set; }

    public int ReviewerId { get; set; }

    public int RevieweeId { get; set; }

    public int Rating { get; set; }

    public string? Comment { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Job Job { get; set; } = null!;

    public virtual User Reviewee { get; set; } = null!;

    public virtual User Reviewer { get; set; } = null!;
}
