using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIGEPP.Api.Models;

[Table("MovimientoEpp")]
public class MovimientoEpp
{
    [Key]
    [Column("id_movimiento")]
    public int IdMovimiento { get; set; }

    [Required]
    [Column("id_trabajador")]
    public int IdTrabajador { get; set; }

    [Required]
    [Column("tipo_movimiento")]
    public string TipoMovimiento { get; set; } = string.Empty;

    [Required]
    [Column("fecha_movimiento")]
    public DateTime FechaMovimiento { get; set; }

    [Required]
    [Column("firma_constancia")]
    public string FirmaConstancia { get; set; } = string.Empty;

    [Required]
    [Column("semaforo_resultante")]
    public string SemaforoResultante { get; set; } = string.Empty;

    [ForeignKey(nameof(IdTrabajador))]
    public Trabajador? Trabajador { get; set; }

    public ICollection<DetalleMovimientoEpp> Detalles { get; set; } = new List<DetalleMovimientoEpp>();
}
