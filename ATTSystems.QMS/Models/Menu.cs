using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ATTSystems.QMS.Models;

public partial class Menu
{
    [Key]
    public int Id { get; set; }

    [StringLength(100)]
    public string MenuName { get; set; } = null!;

    [StringLength(100)]
    public string? ControllerName { get; set; }

    [StringLength(100)]
    public string? ActionName { get; set; }

    [StringLength(100)]
    public string? Icon { get; set; }

    public int? ParentMenuId { get; set; }

    public int? DisplayOrder { get; set; }

    public bool IsActive { get; set; }
}
