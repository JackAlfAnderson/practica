using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StudyPractice.Models;

public partial class Partner
{
    public int Partnerid { get; set; }

    public string Name { get; set; } = null!;

    public string Dirname { get; set; } = null!;

    public string Address { get; set; } = null!;

    public int Partnertypeid { get; set; }

    [Range(0, int.MaxValue)]
    public int Rating { get; set; }

    [Phone]
    public string Phone { get; set; } = null!;

    [EmailAddress]
    public string Email { get; set; } = null!;

    // Вычисляемое поле скидки (не хранится в БД)
    public int Discount => SetDiscount();

    public virtual Partnertype Partnertype { get; set; } = null!;
    public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();

    private int SetDiscount()
    {
        var sum = Sales
            .Select(sale => sale.Products.Select(p => p.Stackcount).Sum())
            .Sum();
        if (sum < 10000) return 0;
        if (sum < 50000) return 5;
        if (sum < 300000) return 10;
        return 15;
    }
}
