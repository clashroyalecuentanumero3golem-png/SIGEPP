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

        return await query.ToListAsync();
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
    [HttpPost]
    public async Task<ActionResult<Trabajador>> CrearTrabajador(Trabajador nuevo)
    {
        bool obraExiste = await _context.Obras.AnyAsync(o => o.IdObra == nuevo.IdObra);
        if (!obraExiste)
            return BadRequest(new { mensaje = "La obra indicada no existe." });

        bool rutDuplicado = await _context.Trabajadores
            .AnyAsync(t => t.Rut == nuevo.Rut && t.IdObra == nuevo.IdObra);
        if (rutDuplicado)
            return BadRequest(new { mensaje = "Ya existe un trabajador con ese RUT en esta obra." });

        if (string.IsNullOrWhiteSpace(nuevo.EstadoInduccion))
            nuevo.EstadoInduccion = "Pendiente";

        if (string.IsNullOrWhiteSpace(nuevo.EstadoSemaforo))
            nuevo.EstadoSemaforo = "Rojo";

        _context.Trabajadores.Add(nuevo);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetTrabajador), new { id = nuevo.IdTrabajador }, nuevo);
    }

    // PATCH: api/trabajadores/5/estado
    [HttpPatch("{id}/estado")]
    public async Task<ActionResult<Trabajador>> ActualizarEstado(
        int id,
        [FromBody] ActualizarEstadoTrabajadorDto dto)
    {
        var trabajador = await _context.Trabajadores.FindAsync(id);
        if (trabajador == null)
            return NotFound(new { mensaje = "Trabajador no encontrado." });

        if (!string.IsNullOrWhiteSpace(dto.EstadoInduccion))
            trabajador.EstadoInduccion = dto.EstadoInduccion;

        if (!string.IsNullOrWhiteSpace(dto.EstadoSemaforo))
            trabajador.EstadoSemaforo = dto.EstadoSemaforo;

        await _context.SaveChangesAsync();
        return Ok(trabajador);
    }
}

public class ActualizarEstadoTrabajadorDto
{
    public string? EstadoInduccion { get; set; }
    public string? EstadoSemaforo { get; set; }
}