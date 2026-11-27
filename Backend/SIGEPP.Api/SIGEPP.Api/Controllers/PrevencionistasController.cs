using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIGEPP.Api.Data;
using SIGEPP.Api.Models;

namespace SIGEPP.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PrevencionistasController : ControllerBase
{
    private readonly AppDbContext _context;

    public PrevencionistasController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/prevencionistas?idObra=1
    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> GetPrevencionistas([FromQuery] int? idObra)
    {
        var query = _context.Prevencionistas.AsQueryable();

        if (idObra.HasValue)
            query = query.Where(p => p.IdObra == idObra.Value);

        var lista = await query
            .Select(p => new
            {
                p.IdPrevencionista,
                p.IdObra,
                p.Rut,
                p.Nombre
            })
            .ToListAsync();

        return Ok(lista);
    }

    // GET: api/prevencionistas/5
    [HttpGet("{id}")]
    public async Task<ActionResult<object>> GetPrevencionista(int id)
    {
        var p = await _context.Prevencionistas.FindAsync(id);
        if (p == null) return NotFound(new { mensaje = "Prevencionista no encontrado." });

        return Ok(new
        {
            p.IdPrevencionista,
            p.IdObra,
            p.Rut,
            p.Nombre
        });
    }

    // POST: api/prevencionistas
    [HttpPost]
    public async Task<ActionResult<object>> CrearPrevencionista(Prevencionista nuevo)
    {
        bool obraExiste = await _context.Obras.AnyAsync(o => o.IdObra == nuevo.IdObra);
        if (!obraExiste)
            return BadRequest(new { mensaje = "La obra indicada no existe." });

        bool rutDuplicado = await _context.Prevencionistas
            .AnyAsync(p => p.Rut == nuevo.Rut && p.IdObra == nuevo.IdObra);
        if (rutDuplicado)
            return BadRequest(new { mensaje = "Ya existe un prevencionista con ese RUT en esta obra." });

        _context.Prevencionistas.Add(nuevo);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetPrevencionista), new { id = nuevo.IdPrevencionista }, new
        {
            nuevo.IdPrevencionista,
            nuevo.IdObra,
            nuevo.Rut,
            nuevo.Nombre
        });
    }
}