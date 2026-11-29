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
    // Al agregar un nuevo EPP al inventario de la obra, sube el umbral y recalcula el semáforo de los trabajadores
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

        await RecalcularSemaforoTrabajadoresObraAsync(nuevo.IdObra);

        return CreatedAtAction(nameof(GetEpp), new { id = nuevo.IdEpp }, nuevo);
    }

    // PUT: api/eppinventario/5
    [HttpPut("{id}")]
    public async Task<ActionResult<EppInventario>> ActualizarEpp(int id, [FromBody] ActualizarEppDto dto)
    {
        var item = await _context.InventarioEpp.FindAsync(id);
        if (item == null)
            return NotFound(new { mensaje = "Ítem de EPP no encontrado." });

        bool obraExiste = await _context.Obras.AnyAsync(o => o.IdObra == dto.IdObra);
        if (!obraExiste)
            return BadRequest(new { mensaje = "La obra indicada no existe." });

        if (dto.StockActual < 0)
            return BadRequest(new { mensaje = "El stock no puede ser menor que 0." });

        int obraAnterior = item.IdObra;

        item.NombreEpp = dto.NombreEpp;
        item.StockActual = dto.StockActual;
        item.IdObra = dto.IdObra;

        await _context.SaveChangesAsync();

        await RecalcularSemaforoTrabajadoresObraAsync(item.IdObra);
        if (obraAnterior != item.IdObra)
            await RecalcularSemaforoTrabajadoresObraAsync(obraAnterior);

        return Ok(item);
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

    private async Task RecalcularSemaforoTrabajadoresObraAsync(int idObra)
    {
        var trabajadoresCtrl = new TrabajadoresController(_context);
        var trabajadores = await _context.Trabajadores
            .Where(t => t.IdObra == idObra)
            .ToListAsync();

        foreach (var t in trabajadores)
        {
            t.EstadoSemaforo = await trabajadoresCtrl.CalcularSemaforoPorEppAsync(t.IdTrabajador, t.IdObra);
        }

        await _context.SaveChangesAsync();
    }
}

public class AjustarStockDto
{
    public int DeltaStock { get; set; }
}

public class ActualizarEppDto
{
    public string NombreEpp { get; set; } = string.Empty;
    public int StockActual { get; set; }
    public int IdObra { get; set; }
}