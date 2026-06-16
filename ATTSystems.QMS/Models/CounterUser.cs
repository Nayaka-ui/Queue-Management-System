using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ATTSystems.QMS.Models;

public partial class CounterUser
{
    [Key]
    public int Id { get; set; }

    public int CounterId { get; set; }

    public int UserId { get; set; }

    [ForeignKey("CounterId")]
    [InverseProperty("CounterUsers")]
    public virtual Counter Counter { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("CounterUsers")]
    public virtual User User { get; set; } = null!;
}
