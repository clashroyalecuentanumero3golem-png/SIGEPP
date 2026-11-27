using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIGEPP.Api.Models;

[Table("Asistencia")]
public class Asistencia
{
    [Key]
    [Column("id_asistencia")]
    public int IdAsistencia { get; set; }

    [Required]
    [Column("id_trabajador")]
    public int IdTrabajador { get; set; }

    [Required]
    [Column("fecha_asistencia", TypeName = "date")]
    public DateOnly FechaAsistencia { get; set; }

    [Required]
    [Column("hora_ingreso", TypeName = "time")]
    public TimeOnly HoraIngreso { get; set; }

    [ForeignKey(nameof(IdTrabajador))]
    public Trabajador? Trabajador { get; set; }
}