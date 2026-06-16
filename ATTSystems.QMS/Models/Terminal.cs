using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ATTSystems.QMS.Models;

public partial class Terminal
{
    [Key]
    public int Id { get; set; }

    [StringLength(100)]
    public string TerminalName { get; set; } = null!;

    [StringLength(100)]
    public string? MacAddress { get; set; }

    [StringLength(100)]
    public string? IpAddress { get; set; }

    public int? DepartmentId { get; set; }

    public int? CounterId { get; set; }

    [StringLength(50)]
    public string DeviceType { get; set; } = null!;

    public bool IsActive { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LastOnline { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedDate { get; set; }

    [ForeignKey("CounterId")]
    [InverseProperty("Terminals")]
    public virtual Counter? Counter { get; set; }

    [ForeignKey("DepartmentId")]
    [InverseProperty("Terminals")]
    public virtual Department? Department { get; set; }
}
