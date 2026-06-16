using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ATTSystems.QMS.Models;

[Table("QueueCallHistory")]
public partial class QueueCallHistory
{
    [Key]
    public long Id { get; set; }

    public long QueueTokenId { get; set; }

    public int CounterId { get; set; }

    public int CalledByUserId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CallTime { get; set; }

    public int RecallCount { get; set; }

    [ForeignKey("CalledByUserId")]
    [InverseProperty("QueueCallHistories")]
    public virtual User CalledByUser { get; set; } = null!;

    [ForeignKey("CounterId")]
    [InverseProperty("QueueCallHistories")]
    public virtual Counter Counter { get; set; } = null!;

    [ForeignKey("QueueTokenId")]
    [InverseProperty("QueueCallHistories")]
    public virtual QueueToken QueueToken { get; set; } = null!;
}
