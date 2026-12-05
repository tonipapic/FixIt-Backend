using System;
using System.Collections.Generic;

namespace FixIt_Backend.Data.Models.Database;

public partial class Status
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Report> Reports { get; set; } = new List<Report>();
}
