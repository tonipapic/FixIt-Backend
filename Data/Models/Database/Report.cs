using System;
using System.Collections.Generic;

namespace FixIt_Backend.Data.Models.Database;

public partial class Report
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;

    public DateTime CreatedDateTime { get; set; }

    public DateTime? RepairedDateTime { get; set; }

    public int StatusId { get; set; }

    public int CategoryId { get; set; }

    public int PriorityId { get; set; }

    public string Address { get; set; } = null!;

    public virtual Category Category { get; set; } = null!;

    public virtual Priority Priority { get; set; } = null!;

    public virtual ICollection<ReportFileUpload> ReportFileUploads { get; set; } = new List<ReportFileUpload>();

    public virtual Status Status { get; set; } = null!;

    public virtual ICollection<UserPrijava> UserPrijavas { get; set; } = new List<UserPrijava>();
}
