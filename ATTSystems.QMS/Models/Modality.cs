using System;
using System.Collections.Generic;

namespace ATTSystems.QMS.Models;

public partial class Modality
{
    public int Id { get; set; }

    public string ModalityCode { get; set; } = null!;

    public string ModalityName { get; set; } = null!;

    public string Prefix { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTime CreatedDate { get; set; }

    public virtual ICollection<QueueToken> QueueTokens { get; set; } = new List<QueueToken>();
}
