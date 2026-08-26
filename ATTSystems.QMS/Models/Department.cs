using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ATTSystems.QMS.Models;

public partial class Department
{
    [Key]
    public int Id { get; set; }

    [StringLength(100)]
    public string DepartmentName { get; set; } = null!;

    [StringLength(10)]
    public string Prefix { get; set; } = null!;

    [StringLength(250)]
    public string? Description { get; set; }

    public bool IsActive { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedDate { get; set; }

    [InverseProperty("Department")]
    public virtual ICollection<Counter> Counters { get; set; } = new List<Counter>();

    [InverseProperty("Department")]
    public virtual ICollection<DailyTokenSequence> DailyTokenSequences { get; set; } = new List<DailyTokenSequence>();

    [InverseProperty("Department")]
    public virtual ICollection<QueueToken> QueueTokens { get; set; } = new List<QueueToken>();

    [InverseProperty("Department")]
    public virtual ICollection<Service> Services { get; set; } = new List<Service>();

    [InverseProperty("Department")]
    public virtual ICollection<Terminal> Terminals { get; set; } = new List<Terminal>();

    [InverseProperty("Department")]
    public virtual ICollection<User> Users { get; set; } = new List<User>();
    public virtual ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();

}
