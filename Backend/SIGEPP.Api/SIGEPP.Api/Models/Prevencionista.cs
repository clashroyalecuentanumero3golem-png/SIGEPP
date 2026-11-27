using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIGEPP.Api.Models;

[Table("Prevencionista")]
public class Prevencionista
{
    [Key]
    [Column("id_prevencionista")]
    public int IdPrevencionista { get; set; }

    [Required]
    [Column("id_obra")]
    public int IdObra { get; set; }

    [Required]
    [Column("rut")]
    public string Rut { get; set; } = string.Empty;

    [Required]
    [Column("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [Column("clave_hash")]
    public string ClaveHash { get; set; } = string.Empty;

    [ForeignKey(nameof(IdObra))]
    public Obra? Obra { get; set; }
}