using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ATTSystems.QMS.Models;

[Table("QueueStatuses")]
public partial class QueueStatus1
{
    [Key]
    public int Id { get; set; }

    [StringLength(100)]
    public string StatusName { get; set; } = null!;
}
