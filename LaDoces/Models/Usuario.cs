using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace LaDoces.Models;

public class Usuario : IdentityUser
{
    [Required]
    [StringLength(100)]

    public string Nome { get; set; }

[DataType(DataType.Date)]
    public DateTime? Datanascimento { get; set; }
    
[StringLength(300)]
    public string Foto { get; set; }
}
