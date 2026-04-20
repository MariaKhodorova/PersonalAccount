using System.ComponentModel.DataAnnotations;
using PersonalAccount.Domain.Core;


namespace PersonalAccount.Domain.Models;

public class FilialModel : DomainModel
{
    [Required]
    [StringLength(255)]
    public string Name {get;set;} = string.Empty;

    
}