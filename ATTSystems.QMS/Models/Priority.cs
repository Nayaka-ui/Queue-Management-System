using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ATTSystems.QMS.Models;

public partial class Priority
{
    [Key]
    public int Id { get; set; }

    [StringLength(100)]
    public string PriorityName { get; set; } = null!;

    public int PriorityOrder { get; set; }

    [StringLength(20)]
    public string? ColorCode { get; set; }

    public bool IsActive { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedDate { get; set; }
}
