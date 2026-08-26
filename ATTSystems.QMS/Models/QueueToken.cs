using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Numerics;

namespace ATTSystems.QMS.Models;

public partial class QueueToken
{
    public long Id { get; set; }

    public string TokenNumber { get; set; } = null!;

    public DateOnly QueueDate { get; set; }

    public int DepartmentId { get; set; }

    public int? ServiceId { get; set; }

    public string? CustomerName { get; set; }

    public string? MobileNumber { get; set; }

    public int StatusId { get; set; }

    public int? CounterId { get; set; }

    public DateTime IssuedTime { get; set; }

    public DateTime? CalledTime { get; set; }

    public DateTime? ServiceStartTime { get; set; }

    public DateTime? CompletedTime { get; set; }

    public string? Remarks { get; set; }

    public int? CreatedBy { get; set; }

    public int? UpdatedBy { get; set; }

    public int? UsedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public int PriorityLevel { get; set; }

    public int? EstimatedWaitMinutes { get; set; }

    public DateTime? MissedDateTime { get; set; }

    public string? PriorityType { get; set; }

    public int? PriorityOrder { get; set; }

    public int? PatientId { get; set; }

    public int? DoctorId { get; set; }

    public DateTime? ReportCompletedTime { get; set; }

    public int? ModalityId { get; set; }

    public string? QueueType { get; set; }

    public DateTime? ScanStartTime { get; set; }

    public DateTime? ReportingStartTime { get; set; }

    public DateTime? CriticalMarkedTime { get; set; }

    public virtual Counter? Counter { get; set; }

    public virtual Department Department { get; set; } = null!;

    public virtual Doctor? Doctor { get; set; }

    public virtual Modality? Modality { get; set; }

    public virtual Patient? Patient { get; set; }

    public virtual ICollection<QueueCallHistory> QueueCallHistories { get; set; } = new List<QueueCallHistory>();

    public virtual Service? Service { get; set; }

    public virtual QueueStatus Status { get; set; } = null!;

    public virtual User? UsedByNavigation { get; set; }
}

