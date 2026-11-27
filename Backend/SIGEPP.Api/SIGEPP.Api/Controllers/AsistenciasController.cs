using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIGEPP.Api.Data;
using SIGEPP.Api.Models;

namespace SIGEPP.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AsistenciasController : ControllerBase
{
    private readonly AppDbContext _context;

    public AsistenciasController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/asistencias?idTrabajador=1&fecha=2026-11-27
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Asistencia>>> GetAsistencias(
        [FromQuery] int? idTrabajador,
        [FromQuery] DateOnly? fecha)
    {
        var query = _context.Asistencias.AsQueryable();

        if (idTrabajador.HasValue)
            query = query.Where(a => a.IdTrabajador == idTrabajador.Value);

        if (fecha.HasValue)
            query = query.Where(a => a.FechaAsistencia == fecha.Value);

        return await query
            .OrderByDescending(a => a.FechaAsistencia)
            .ThenByDescending(a => a.HoraIngreso)
            .ToListAsync();
    }

    // POST: api/asistencias
    [HttpPost]
    public async Task<ActionResult<Asistencia>> RegistrarAsistencia(Asistencia nueva)
    {
        var trabajador = await _context.Trabajadores.FindAsync(nueva.IdTrabajador);
        if (trabajador == null)
            return BadRequest(new { mensaje = "El trabajador indicado no existe." });

        bool yaRegistradoHoy = await _context.Asistencias
            .AnyAsync(a => a.IdTrabajador == nueva.IdTrabajador
                        && a.FechaAsistencia == nueva.FechaAsistencia);

        if (yaRegistradoHoy)
            return BadRequest(new { mensaje = "El trabajador ya tiene asistencia registrada en esa fecha." });

        _context.Asistencias.Add(nueva);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAsistencias), new { idTrabajador = nueva.IdTrabajador }, nueva);
    }
}