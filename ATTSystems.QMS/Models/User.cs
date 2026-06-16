using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ATTSystems.QMS.Models;

[Index("Username", Name = "UQ__Users__536C85E480283859", IsUnique = true)]
public partial class User
{
    [Key]
    public int Id { get; set; }

    [StringLength(100)]
    public string FullName { get; set; } = null!;

    [StringLength(50)]
    public string Username { get; set; } = null!;

    [StringLength(500)]
    public string PasswordHash { get; set; } = null!;

    public int RoleId { get; set; }

    public bool IsActive { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedDate { get; set; }

    [StringLength(50)]
    public string? CounterNumber { get; set; }

    public int? DepartmentId { get; set; }

    [StringLength(20)]
    public string? MobileNumber { get; set; }

    [StringLength(100)]
    public string? Email { get; set; }

    [InverseProperty("User")]
    public virtual ICollection<CounterUser> CounterUsers { get; set; } = new List<CounterUser>();

    [ForeignKey("DepartmentId")]
    [InverseProperty("Users")]
    public virtual Department? Department { get; set; }

    [InverseProperty("CalledByUser")]
    public virtual ICollection<QueueCallHistory> QueueCallHistories { get; set; } = new List<QueueCallHistory>();

    [InverseProperty("UsedByNavigation")]
    public virtual ICollection<QueueToken> QueueTokens { get; set; } = new List<QueueToken>();

    [ForeignKey("RoleId")]
    [InverseProperty("Users")]
    public virtual Role Role { get; set; } = null!;
}
