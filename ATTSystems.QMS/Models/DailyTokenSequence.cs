using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ATTSystems.QMS.Models;

[Table("DailyTokenSequence")]
public partial class DailyTokenSequence
{
    [Key]
    public int Id { get; set; }

    public int DepartmentId { get; set; }

    public DateOnly QueueDate { get; set; }

    public int LastTokenNumber { get; set; }

    [ForeignKey("DepartmentId")]
    [InverseProperty("DailyTokenSequences")]
    public virtual Department Department { get; set; } = null!;
}
