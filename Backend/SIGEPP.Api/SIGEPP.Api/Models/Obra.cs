using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIGEPP.Api.Models;

[Table("Obra")]
public class Obra
{
    [Key]
    [Column("id_obra")]
    public int IdObra { get; set; }

    [Required]
    [Column("nombre_obra")]
    public string NombreObra { get; set; } = string.Empty;

    [Required]
    [Column("codigo_unico")]
    public string CodigoUnico { get; set; } = string.Empty;

    public ICollection<Prevencionista> Prevencionistas { get; set; } = new List<Prevencionista>();
    public ICollection<Trabajador> Trabajadores { get; set; } = new List<Trabajador>();
    public ICollection<EppInventario> InventarioEpp { get; set; } = new List<EppInventario>();
}