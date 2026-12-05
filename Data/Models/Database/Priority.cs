using System;
using System.Collections.Generic;

namespace FixIt_Backend.Data.Models.Database;

public partial class Priority
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int Weight { get; set; }

    public virtual ICollection<Report> Reports { get; set; } = new List<Report>();
}
