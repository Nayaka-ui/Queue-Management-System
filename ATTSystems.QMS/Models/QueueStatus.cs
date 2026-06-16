using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ATTSystems.QMS.Models;

[Table("QueueStatus")]
public partial class QueueStatus
{
    [Key]
    public int Id { get; set; }

    [StringLength(50)]
    public string StatusName { get; set; } = null!;

    [InverseProperty("Status")]
    public virtual ICollection<QueueToken> QueueTokens { get; set; } = new List<QueueToken>();
}
