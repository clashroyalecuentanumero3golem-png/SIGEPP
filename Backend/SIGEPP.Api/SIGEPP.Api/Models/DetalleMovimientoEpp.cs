using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIGEPP.Api.Models;

[Table("DetalleMovimientoEpp")]
public class DetalleMovimientoEpp
{
    [Key]
    [Column("id_detalle")]
    public int IdDetalle { get; set; }

    [Required]
    [Column("id_movimiento")]
    public int IdMovimiento { get; set; }

    [Required]
    [Column("id_epp")]
    public int IdEpp { get; set; }

    [Required]
    [Column("cantidad")]
    public int Cantidad { get; set; }

    [ForeignKey(nameof(IdMovimiento))]
    public MovimientoEpp? MovimientoEpp { get; set; }

    [ForeignKey(nameof(IdEpp))]
    public EppInventario? EppInventario { get; set; }
}