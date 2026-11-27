using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIGEPP.Api.Models;

[Table("Trabajador")]
public class Trabajador
{
    [Key]
    [Column("id_trabajador")]
    public int IdTrabajador { get; set; }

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
    [Column("cargo")]
    public string Cargo { get; set; } = string.Empty;

    [Required]
    [Column("estado_induccion")]
    public string EstadoInduccion { get; set; } = "Pendiente";

    [Required]
    [Column("estado_semaforo")]
    public string EstadoSemaforo { get; set; } = "Rojo";

    [ForeignKey(nameof(IdObra))]
    public Obra? Obra { get; set; }

    public ICollection<Asistencia> Asistencias { get; set; } = new List<Asistencia>();
    public ICollection<Inspeccion> Inspecciones { get; set; } = new List<Inspeccion>();
    public ICollection<MovimientoEpp> MovimientosEpp { get; set; } = new List<MovimientoEpp>();
}