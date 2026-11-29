using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIGEPP.Api.Data;
using SIGEPP.Api.Models;

namespace SIGEPP.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TrabajadoresController : ControllerBase
{
    private readonly AppDbContext _context;

    private static readonly string[] EstadosInduccionValidos =
    [
        "Sin inducción",
        "Pendiente",
        "Completado"
    ];

    public TrabajadoresController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/trabajadores?idObra=1
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Trabajador>>> GetTrabajadores([FromQuery] int? idObra)
    {
        var query = _context.Trabajadores.AsQueryable();

        if (idObra.HasValue)
            query = query.Where(t => t.IdObra == idObra.Value);

        return await query.OrderBy(t => t.IdTrabajador).ToListAsync();
    }

    // GET: api/trabajadores/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Trabajador>> GetTrabajador(int id)
    {
        var trabajador = await _context.Trabajadores.FindAsync(id);
        if (trabajador == null)
            return NotFound(new { mensaje = "Trabajador no encontrado." });

        return trabajador;
    }

    // POST: api/trabajadores
    // Siempre inicia en "Rojo" (sin EPP) y no permite elegir semáforo al crear
    [HttpPost]
    public async Task<ActionResult<Trabajador>> CrearTrabajador([FromBody] CrearTrabajadorDto dto)
    {
        bool obraExiste = await _context.Obras.AnyAsync(o => o.IdObra == dto.IdObra);
        if (!obraExiste)
            return BadRequest(new { mensaje = "La obra indicada no existe." });

        var rutLimpio = dto.Rut.Trim();
        bool rutDuplicado = await _context.Trabajadores
            .AnyAsync(t => t.Rut == rutLimpio && t.IdObra == dto.IdObra);
        if (rutDuplicado)
            return BadRequest(new { mensaje = "Ya existe un trabajador con ese RUT en esta obra." });

        var induccion = NormalizarInduccion(dto.EstadoInduccion) ?? "Sin inducción";

        var nuevo = new Trabajador
        {
            IdObra = dto.IdObra,
            Rut = rutLimpio,
            Nombre = dto.Nombre.Trim(),
            Cargo = dto.Cargo.Trim(),
            EstadoInduccion = induccion,
            EstadoSemaforo = "Rojo"
        };

        _context.Trabajadores.Add(nuevo);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetTrabajador), new { id = nuevo.IdTrabajador }, nuevo);
    }

    // PATCH: api/trabajadores/5/induccion
    [HttpPatch("{id}/induccion")]
    public async Task<ActionResult<Trabajador>> ActualizarInduccion(
        int id,
        [FromBody] ActualizarInduccionDto dto)
    {
        var trabajador = await _context.Trabajadores.FindAsync(id);
        if (trabajador == null)
            return NotFound(new { mensaje = "Trabajador no encontrado." });

        var induccion = NormalizarInduccion(dto.EstadoInduccion);
        if (induccion == null)
            return BadRequest(new { mensaje = "Estado de inducción inválido. Use: Sin inducción, Pendiente o Completado." });

        trabajador.EstadoInduccion = induccion;
        await _context.SaveChangesAsync();

        return Ok(trabajador);
    }

    // PATCH: api/trabajadores/5/estado (mantiene compatibilidad y recalcula semáforo si corresponde)
    [HttpPatch("{id}/estado")]
    public async Task<ActionResult<Trabajador>> ActualizarEstado(
        int id,
        [FromBody] ActualizarEstadoTrabajadorDto dto)
    {
        var trabajador = await _context.Trabajadores.FindAsync(id);
        if (trabajador == null)
            return NotFound(new { mensaje = "Trabajador no encontrado." });

        if (!string.IsNullOrWhiteSpace(dto.EstadoInduccion))
        {
            var induccion = NormalizarInduccion(dto.EstadoInduccion);
            if (induccion == null)
                return BadRequest(new { mensaje = "Estado de inducción inválido. Use: Sin inducción, Pendiente o Completado." });

            trabajador.EstadoInduccion = induccion;
        }

        if (dto.RecalcularSemaforo == true)
        {
            trabajador.EstadoSemaforo = await CalcularSemaforoPorEppAsync(trabajador.IdTrabajador, trabajador.IdObra);
        }

        await _context.SaveChangesAsync();
        return Ok(trabajador);
    }

    // DELETE: api/trabajadores/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> EliminarTrabajador(int id)
    {
        var trabajador = await _context.Trabajadores
            .Include(t => t.MovimientosEpp)
            .Include(t => t.Inspecciones)
            .Include(t => t.Asistencias)
            .FirstOrDefaultAsync(t => t.IdTrabajador == id);

        if (trabajador == null)
            return NotFound(new { mensaje = "Trabajador no encontrado." });

        if (trabajador.MovimientosEpp.Count > 0 ||
            trabajador.Inspecciones.Count > 0 ||
            trabajador.Asistencias.Count > 0)
        {
            return Conflict(new
            {
                mensaje = "No se puede eliminar el trabajador porque tiene movimientos EPP, inspecciones o asistencias asociadas."
            });
        }

        _context.Trabajadores.Remove(trabajador);
        await _context.SaveChangesAsync();

        return Ok(new { mensaje = "Trabajador eliminado correctamente." });
    }

    // Calcula semáforo según cantidad de tipos de EPP distintos asignados vs meta de la obra
    // Meta inicial = 4 (casco, calzado, chaleco, lentes); sube automáticamente si se agregan más tipos de EPP en la obra
    public async Task<string> CalcularSemaforoPorEppAsync(int idTrabajador, int idObra)
    {
        int metaEpp = await ObtenerMetaEppObraAsync(idObra);

        var movimientos = await _context.MovimientosEpp
            .Include(m => m.Detalles)
            .Where(m => m.IdTrabajador == idTrabajador)
            .ToListAsync();

        var saldoPorEpp = new Dictionary<int, int>();

        foreach (var mov in movimientos)
        {
            string tipo = mov.TipoMovimiento.Trim().ToLowerInvariant();
            int signo = tipo == "devolucion" ? -1 : 1;

            foreach (var det in mov.Detalles)
            {
                saldoPorEpp.TryGetValue(det.IdEpp, out int actual);
                int nuevoSaldo = Math.Max(0, actual + (signo * det.Cantidad));
                saldoPorEpp[det.IdEpp] = nuevoSaldo;
            }
        }

        int itemsActivos = saldoPorEpp.Count(kv => kv.Value > 0);

        if (itemsActivos <= 0)
            return "Rojo";

        if (itemsActivos < metaEpp)
            return "Naranja";

        return "Verde";
    }

    public async Task<int> ObtenerMetaEppObraAsync(int idObra)
    {
        int totalCatalogoObra = await _context.InventarioEpp
            .CountAsync(e => e.IdObra == idObra);

        // Mínimo 4 (kit base: casco, calzado, chaleco, lentes); si hay más elementos en la obra, sube el umbral
        return Math.Max(4, totalCatalogoObra);
    }

    private static string? NormalizarInduccion(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
            return null;

        var limpio = valor.Trim();
        return EstadosInduccionValidos.FirstOrDefault(
            e => string.Equals(e, limpio, StringComparison.OrdinalIgnoreCase));
    }
}

public class CrearTrabajadorDto
{
    public int IdObra { get; set; }
    public string Rut { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Cargo { get; set; } = string.Empty;
    public string? EstadoInduccion { get; set; }
}

public class ActualizarInduccionDto
{
    public string EstadoInduccion { get; set; } = string.Empty;
}

public class ActualizarEstadoTrabajadorDto
{
    public string? EstadoInduccion { get; set; }
    public bool? RecalcularSemaforo { get; set; }
}