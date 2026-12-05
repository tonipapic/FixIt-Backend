using System;
using System.Collections.Generic;

namespace FixIt_Backend.Data.Models.Database;

public partial class ReportFileUpload
{
    public int Id { get; set; }

    public int ReportId { get; set; }

    public int FileUploadId { get; set; }

    public virtual FileUpload FileUpload { get; set; } = null!;

    public virtual Report Report { get; set; } = null!;
}
