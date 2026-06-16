using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ATTSystems.QMS.Models;

[Index("SettingKey", Name = "UQ__AppSetti__01E719ADEE097542", IsUnique = true)]
public partial class AppSetting
{
    [Key]
    public int Id { get; set; }

    [StringLength(100)]
    public string SettingKey { get; set; } = null!;

    [StringLength(500)]
    public string? SettingValue { get; set; }
}
