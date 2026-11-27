using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIGEPP.Api.Models;

[Table("EppInventario")]
public class EppInventario
{
    [Key]
    [Column("id_epp")]
    public int IdEpp { get; set; }

    [Required]
    [Column("id_obra")]
    public int IdObra { get; set; }

    [Required]
    [Column("nombre_epp")]
    public string NombreEpp { get; set; } = string.Empty;

    [Required]
    [Column("stock_actual")]
    public int StockActual { get; set; }

    [ForeignKey(nameof(IdObra))]
    public Obra? Obra { get; set; }

    public ICollection<DetalleMovimientoEpp> DetallesMovimiento { get; set; } = new List<DetalleMovimientoEpp>();
}