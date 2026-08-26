using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ATTSystems.QMS.Models;

public partial class Patient
{
    public int Id { get; set; }

    public string? PatientCode { get; set; }

    public string PatientName { get; set; } = null!;

    public string? MobileNumber { get; set; }

    public string? Gender { get; set; }

    public int? Age { get; set; }

    public string? Address { get; set; }

    public DateTime CreatedDate { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<QueueToken> QueueTokens { get; set; } = new List<QueueToken>();
}
