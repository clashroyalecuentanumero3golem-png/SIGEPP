using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIGEPP.Api.Models;

[Table("Inspeccion")]
public class Inspeccion
{
    [Key]
    [Column("id_inspeccion")]
    public int IdInspeccion { get; set; }

    [Required]
    [Column("id_trabajador")]
    public int IdTrabajador { get; set; }

    [Column("id_epp")]
    public int? IdEpp { get; set; }

    [Required]
    [Column("fecha_inspeccion")]
    public DateTime FechaInspeccion { get; set; }

    [Required]
    [Column("uso_correcto")]
    public bool UsoCorrecto { get; set; }

    [Required]
    [Column("estado_fisico")]
    public string EstadoFisico { get; set; } = string.Empty;

    [Column("observacion")]
    public string? Observacion { get; set; }

    [ForeignKey(nameof(IdTrabajador))]
    public Trabajador? Trabajador { get; set; }
}