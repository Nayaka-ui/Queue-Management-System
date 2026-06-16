using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ATTSystems.QMS.Models;

public partial class Patient
{
    [Key]
    public int Id { get; set; }

    [StringLength(50)]
    public string? PatientCode { get; set; }

    [StringLength(200)]
    public string PatientName { get; set; } = null!;

    [StringLength(20)]
    public string? MobileNumber { get; set; }

    [StringLength(20)]
    public string? Gender { get; set; }

    public int? Age { get; set; }

    [StringLength(500)]
    public string? Address { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedDate { get; set; }

    [InverseProperty("Patient")]
    public virtual ICollection<QueueToken> QueueTokens { get; set; } = new List<QueueToken>();
}
