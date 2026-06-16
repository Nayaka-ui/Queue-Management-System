using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ATTSystems.QMS.Models;

[Index("DepartmentId", Name = "IX_QueueTokens_DepartmentId")]
[Index("QueueDate", Name = "IX_QueueTokens_QueueDate")]
[Index("StatusId", Name = "IX_QueueTokens_StatusId")]
[Index("TokenNumber", Name = "IX_QueueTokens_TokenNumber")]
public partial class QueueToken
{
    [Key]
    public long Id { get; set; }

    [StringLength(20)]
    public string TokenNumber { get; set; } = null!;

    public DateOnly QueueDate { get; set; }

    public int DepartmentId { get; set; }

    public int? ServiceId { get; set; }

    [StringLength(100)]
    public string? CustomerName { get; set; }

    [StringLength(20)]
    public string? MobileNumber { get; set; }

    public int StatusId { get; set; }

    public int? CounterId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime IssuedTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CalledTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ServiceStartTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CompletedTime { get; set; }

    [StringLength(500)]
    public string? Remarks { get; set; }

    public int? CreatedBy { get; set; }

    public int? UpdatedBy { get; set; }

    public int? UsedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? UpdatedDate { get; set; }

    public int PriorityLevel { get; set; }

    public int? EstimatedWaitMinutes { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? MissedDateTime { get; set; }

    [StringLength(50)]
    public string? PriorityType { get; set; }

    public int? PriorityOrder { get; set; }

    public int? PatientId { get; set; }

    [ForeignKey("CounterId")]
    [InverseProperty("QueueTokens")]
    public virtual Counter? Counter { get; set; }

    [ForeignKey("DepartmentId")]
    [InverseProperty("QueueTokens")]
    public virtual Department Department { get; set; } = null!;

    [ForeignKey("PatientId")]
    [InverseProperty("QueueTokens")]
    public virtual Patient? Patient { get; set; }

    [InverseProperty("QueueToken")]
    public virtual ICollection<QueueCallHistory> QueueCallHistories { get; set; } = new List<QueueCallHistory>();

    [ForeignKey("ServiceId")]
    [InverseProperty("QueueTokens")]
    public virtual Service? Service { get; set; }

    [ForeignKey("StatusId")]
    [InverseProperty("QueueTokens")]
    public virtual QueueStatus Status { get; set; } = null!;

    [ForeignKey("UsedBy")]
    [InverseProperty("QueueTokens")]
    public virtual User? UsedByNavigation { get; set; }
}
