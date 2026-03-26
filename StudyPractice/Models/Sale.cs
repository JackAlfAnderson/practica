using System;
using System.Collections.Generic;

namespace StudyPractice.Models;

public partial class Sale
{
    public int Saleid { get; set; }

    public DateOnly Date { get; set; }

    public int Partnerid { get; set; }

    public virtual Partner Partner { get; set; } = null!;

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
