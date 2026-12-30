using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RestWithASPNET10Erudio.Models.Base;

namespace RestWithASPNET10Erudio.Models;


// Anottation que define como tabela. O nome precisa ser igual ao da tabela física
[Table("person")]
public class Person : BaseEntity
{  
    [Required]  // Campo é obrigatório
    [Column("first_name", TypeName = "varchar(80)")]  // Nome pode variar
    [MaxLength(80)]
    public string FirstName { get; set; }

    [Required]
    [Column("last_name", TypeName = "varchar(80)")]
    [MaxLength(80)]
    public string LastName { get; set; }

    [Required]
    [Column("address", TypeName = "varchar(100)")]
    [MaxLength(100)]
    public string Address { get; set; }

    [Required]
    [Column("gender", TypeName = "Varchar(6)")]
    [MaxLength(6)]
    public string Gender { get; set; }
}
