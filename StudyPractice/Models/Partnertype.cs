using System;
using System.Collections.Generic;

namespace StudyPractice.Models;

public partial class Partnertype
{
    public int Partnertypeid { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Partner> Partners { get; set; } = new List<Partner>();
}
