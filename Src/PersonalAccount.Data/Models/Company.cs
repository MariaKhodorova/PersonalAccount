using System;
using System.Collections.Generic;

namespace PersonalAccount.Data.Models;

public partial class Company
{
    public Guid Id { get; set; }

    public string? Inn { get; set; }

    public string? Name { get; set; }

    public string? Address { get; set; }

     public virtual ICollection<Filial> Filial { get; set; } = new List<Filial>();

}
