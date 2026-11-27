using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIGEPP.Api.Data;
using SIGEPP.Api.Models;

namespace SIGEPP.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EppInventarioController : ControllerBase
{
    private readonly AppDbContext _context;

    public EppInventarioController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/eppinventario?idObra=1
    [HttpGet]
    public async Task<ActionResult<IEnumerable<EppInventario>>> GetInventario([FromQuery] int? idObra)
    {
        var query = _context.InventarioEpp.AsQueryable();

        if (idObra.HasValue)
            query = query.Where(e => e.IdObra == idObra.Value);

        return await query.ToListAsync();
    }

    // GET: api/eppinventario/5
    [HttpGet("{id}")]
    public async Task<ActionResult<EppInventario>> GetEpp(int id)
    {
        var item = await _context.InventarioEpp.FindAsync(id);
        if (item == null)
            return NotFound(new { mensaje = "Ítem de EPP no encontrado." });

        return item;
    }

    // POST: api/eppinventario
    [HttpPost]
    public async Task<ActionResult<EppInventario>> CrearEpp(EppInventario nuevo)
    {
        bool obraExiste = await _context.Obras.AnyAsync(o => o.IdObra == nuevo.IdObra);
        if (!obraExiste)
            return BadRequest(new { mensaje = "La obra indicada no existe." });

        if (nuevo.StockActual < 0)
            return BadRequest(new { mensaje = "El stock inicial no puede ser menor que 0." });

        _context.InventarioEpp.Add(nuevo);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetEpp), new { id = nuevo.IdEpp }, nuevo);
    }

    // PATCH: api/eppinventario/5/stock
    [HttpPatch("{id}/stock")]
    public async Task<ActionResult<EppInventario>> AjustarStock(int id, [FromBody] AjustarStockDto dto)
    {
        var item = await _context.InventarioEpp.FindAsync(id);
        if (item == null)
            return NotFound(new { mensaje = "Ítem de EPP no encontrado." });

        int nuevoStock = item.StockActual + dto.DeltaStock;
        if (nuevoStock < 0)
            return BadRequest(new { mensaje = "El stock resultante no puede ser menor que 0." });

        item.StockActual = nuevoStock;
        await _context.SaveChangesAsync();

        return Ok(item);
    }
}

public class AjustarStockDto
{
    public int DeltaStock { get; set; }
}
