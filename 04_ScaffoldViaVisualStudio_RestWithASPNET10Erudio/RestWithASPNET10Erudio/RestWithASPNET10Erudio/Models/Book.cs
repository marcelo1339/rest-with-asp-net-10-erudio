using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestWithASPNET10Erudio.Models;

[Table("books")]
public class Book
{
    [Key]
    [Column("id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [Required]
    [Column("title", TypeName = "VARCHAR(MAX)")]
    public string Title { get; set; }

    [Required]
    [Column("author", TypeName = "VARCHAR(MAX)")]
    public string Author { get; set; }

    [Required]
    [Column("price", TypeName = "DECIMAL(18,2)")]
    public decimal Price { get; set; }

    [Required]
    [Column("launch_date", TypeName = "DATETIME2")]
    public DateTime LaunchDate { get; set; }
}
