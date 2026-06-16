using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ATTSystems.QMS.Models;

public partial class Service
{
    [Key]
    public int Id { get; set; }

    public int DepartmentId { get; set; }

    [StringLength(100)]
    public string ServiceName { get; set; } = null!;

    public int? AverageServiceTime { get; set; }

    public bool IsActive { get; set; }

    [StringLength(20)]
    public string? ServiceCode { get; set; }

    public int DisplayOrder { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedDate { get; set; }

    [ForeignKey("DepartmentId")]
    [InverseProperty("Services")]
    public virtual Department Department { get; set; } = null!;

    [InverseProperty("Service")]
    public virtual ICollection<QueueToken> QueueTokens { get; set; } = new List<QueueToken>();
}
