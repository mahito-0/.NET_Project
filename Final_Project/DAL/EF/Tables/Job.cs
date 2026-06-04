using System;
using System.Collections.Generic;

namespace DAL.EF.Tables;

public partial class Job
{
    public int Id { get; set; }

    public int ClientId { get; set; }

    public int CategoryId { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public decimal Budget { get; set; }

    public int Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime Deadline { get; set; }

    public virtual ICollection<Application> Applications { get; set; } = new List<Application>();

    public virtual User Client { get; set; } = null!;

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
}
