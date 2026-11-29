using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIGEPP.Api.Data;
using SIGEPP.Api.Models;

namespace SIGEPP.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InspeccionesController : ControllerBase
{
    private readonly AppDbContext _context;

    public InspeccionesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/inspecciones?idTrabajador=1
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Inspeccion>>> GetInspecciones([FromQuery] int? idTrabajador)
    {
        var query = _context.Inspecciones.AsQueryable();

        if (idTrabajador.HasValue)
            query = query.Where(i => i.IdTrabajador == idTrabajador.Value);

        return await query
            .OrderByDescending(i => i.FechaInspeccion)
            .ToListAsync();
    }

    // POST: api/inspecciones
    [HttpPost]
    public async Task<ActionResult<object>> RegistrarInspeccion(Inspeccion nueva)
    {
        var trabajador = await _context.Trabajadores.FindAsync(nueva.IdTrabajador);
        if (trabajador == null)
            return BadRequest(new { mensaje = "El trabajador indicado no existe." });

        if (nueva.FechaInspeccion == default)
            nueva.FechaInspeccion = DateTime.UtcNow;
        else
            nueva.FechaInspeccion = DateTime.SpecifyKind(nueva.FechaInspeccion, DateTimeKind.Utc);

        _context.Inspecciones.Add(nueva);
        await _context.SaveChangesAsync();

        string estadoNormalizado = nueva.EstadoFisico.Trim().ToLowerInvariant();
        bool esDañadoOVencido = estadoNormalizado is "dañado" or "danado" or "vencido";

        if (esDañadoOVencido)
        {
            trabajador.EstadoSemaforo = "Naranja";
        }
        else if (!nueva.UsoCorrecto || estadoNormalizado == "malo")
        {
            trabajador.EstadoSemaforo = "Rojo";
        }
        else
        {
            var trabajadoresCtrl = new TrabajadoresController(_context);
            trabajador.EstadoSemaforo = await trabajadoresCtrl.CalcularSemaforoPorEppAsync(
                trabajador.IdTrabajador,
                trabajador.IdObra);
        }

        await _context.SaveChangesAsync();

        return Ok(new
        {
            inspeccion = nueva,
            semaforoActualizado = trabajador.EstadoSemaforo
        });
    }
}