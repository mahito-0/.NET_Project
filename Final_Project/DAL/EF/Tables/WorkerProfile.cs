using System;
using System.Collections.Generic;

namespace DAL.EF.Tables;

public partial class WorkerProfile
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int CategoryId { get; set; }

    public virtual User User { get; set; } = null!;
}
