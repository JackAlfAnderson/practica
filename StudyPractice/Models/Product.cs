using System;
using System.Collections.Generic;

namespace StudyPractice.Models;

public partial class Product
{
    public int Productid { get; set; }

    public string Name { get; set; } = null!;

    public int Stackcount { get; set; }

    public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();
}
