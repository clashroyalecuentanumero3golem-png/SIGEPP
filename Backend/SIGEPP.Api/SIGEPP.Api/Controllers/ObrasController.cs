using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIGEPP.Api.Data;
using SIGEPP.Api.Models;

namespace SIGEPP.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ObrasController : ControllerBase
{
    private readonly AppDbContext _context;

    public ObrasController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/obras
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Obra>>> GetObras()
    {
        return await _context.Obras.ToListAsync();
    }

    // GET: api/obras/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Obra>> GetObra(int id)
    {
        var obra = await _context.Obras.FindAsync(id);
        if (obra == null) return NotFound(new { mensaje = "Obra no encontrada." });

        return obra;
    }

    // POST: api/obras
    [HttpPost]
    public async Task<ActionResult<Obra>> CrearObra(Obra nuevaObra)
    {
        bool existeCodigo = await _context.Obras
            .AnyAsync(o => o.CodigoUnico == nuevaObra.CodigoUnico);

        if (existeCodigo)
            return BadRequest(new { mensaje = "Ya existe una obra con ese código único." });

        _context.Obras.Add(nuevaObra);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetObra), new { id = nuevaObra.IdObra }, nuevaObra);
    }

    // POST: api/obras/login-codigo
    [HttpPost("login-codigo")]
    public async Task<ActionResult<object>> LoginPorCodigo([FromBody] LoginObraDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.CodigoUnico))
            return BadRequest(new { mensaje = "Debes ingresar el código único de obra." });

        string codigoNormalizado = dto.CodigoUnico.Trim();

        var obra = await _context.Obras
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.CodigoUnico == codigoNormalizado);

        if (obra == null)
            return Unauthorized(new { mensaje = "Código único de obra inválido." });

        return Ok(new
        {
            idObra = obra.IdObra,
            nombreObra = obra.NombreObra,
            codigoUnico = obra.CodigoUnico
        });
    }
}

public class LoginObraDto
{
    public string CodigoUnico { get; set; } = string.Empty;
}