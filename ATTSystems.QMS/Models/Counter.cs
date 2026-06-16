using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ATTSystems.QMS.Models;

public partial class Counter
{
    [Key]
    public int Id { get; set; }

    [StringLength(50)]
    public string CounterName { get; set; } = null!;

    public int DepartmentId { get; set; }

    public int CounterNumber { get; set; }

    public bool IsActive { get; set; }

    public int? CompanyId { get; set; }

    [StringLength(20)]
    public string? CounterCode { get; set; }

    public int DisplayOrder { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedDate { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("Counters")]
    public virtual Company? Company { get; set; }

    [InverseProperty("Counter")]
    public virtual ICollection<CounterUser> CounterUsers { get; set; } = new List<CounterUser>();

    [ForeignKey("DepartmentId")]
    [InverseProperty("Counters")]
    public virtual Department Department { get; set; } = null!;

    [InverseProperty("Counter")]
    public virtual ICollection<QueueCallHistory> QueueCallHistories { get; set; } = new List<QueueCallHistory>();

    [InverseProperty("Counter")]
    public virtual ICollection<QueueToken> QueueTokens { get; set; } = new List<QueueToken>();

    [InverseProperty("Counter")]
    public virtual ICollection<Terminal> Terminals { get; set; } = new List<Terminal>();
}
