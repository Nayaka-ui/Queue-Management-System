using System;
using System.Collections.Generic;

namespace ATTSystems.QMS.Models;

public partial class Doctor
{
    public int Id { get; set; }

    public string FullName { get; set; } = null!;

    public string? RegistrationNumber { get; set; }

    public string? Specialization { get; set; }

    public int DepartmentId { get; set; }

    public string? MobileNumber { get; set; }

    public string? EmailAddress { get; set; }

    public string? Qualification { get; set; }

    public int? ExperienceYears { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedDate { get; set; }

    public virtual Department Department { get; set; } = null!;

    public virtual ICollection<QueueToken> QueueTokens { get; set; } = new List<QueueToken>();
}
