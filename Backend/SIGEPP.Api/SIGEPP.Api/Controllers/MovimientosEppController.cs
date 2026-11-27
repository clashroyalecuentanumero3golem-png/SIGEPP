using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIGEPP.Api.Data;
using SIGEPP.Api.Models;

namespace SIGEPP.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MovimientosEppController : ControllerBase
{
    private readonly AppDbContext _context;

    public MovimientosEppController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/movimientosepp?idTrabajador=1
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MovimientoEpp>>> GetMovimientos([FromQuery] int? idTrabajador)
    {
        var query = _context.MovimientosEpp
            .Include(m => m.Detalles)
            .AsQueryable();

        if (idTrabajador.HasValue)
            query = query.Where(m => m.IdTrabajador == idTrabajador.Value);

        return await query
            .OrderByDescending(m => m.FechaMovimiento)
            .ToListAsync();
    }

    // POST: api/movimientosepp
    [HttpPost]
    public async Task<ActionResult<object>> RegistrarMovimiento([FromBody] CrearMovimientoEppDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.FirmaConstancia))
            return BadRequest(new { mensaje = "La firma o constancia es obligatoria para registrar el movimiento." });

        if (dto.Detalles == null || dto.Detalles.Count == 0)
            return BadRequest(new { mensaje = "Debe incluir al menos un EPP en el detalle del movimiento." });

        var trabajador = await _context.Trabajadores.FindAsync(dto.IdTrabajador);
        if (trabajador == null)
            return BadRequest(new { mensaje = "El trabajador indicado no existe." });

        string tipo = dto.TipoMovimiento.Trim().ToLowerInvariant();
        if (tipo != "entrega" && tipo != "reposicion" && tipo != "devolucion")
            return BadRequest(new { mensaje = "Tipo de movimiento inválido. Use: Entrega, Reposicion o Devolucion." });

        await using var tx = await _context.Database.BeginTransactionAsync();

        var movimiento = new MovimientoEpp
        {
            IdTrabajador = dto.IdTrabajador,
            TipoMovimiento = dto.TipoMovimiento.Trim(),
            FechaMovimiento = dto.FechaMovimiento == default
                ? DateTime.UtcNow
                : DateTime.SpecifyKind(dto.FechaMovimiento, DateTimeKind.Utc),
            FirmaConstancia = dto.FirmaConstancia.Trim(),
            SemaforoResultante = "Verde"
        };

        foreach (var detDto in dto.Detalles)
        {
            if (detDto.Cantidad <= 0)
                return BadRequest(new { mensaje = "La cantidad de cada ítem debe ser mayor que 0." });

            var epp = await _context.InventarioEpp.FindAsync(detDto.IdEpp);
            if (epp == null)
                return BadRequest(new { mensaje = $"El EPP con ID {detDto.IdEpp} no existe en inventario." });

            if (tipo == "entrega" || tipo == "reposicion")
            {
                if (epp.StockActual - detDto.Cantidad < 0)
                    return BadRequest(new { mensaje = $"Stock insuficiente para '{epp.NombreEpp}' (stock actual: {epp.StockActual})." });

                epp.StockActual -= detDto.Cantidad;
            }
            else if (tipo == "devolucion")
            {
                epp.StockActual += detDto.Cantidad;
            }

            movimiento.Detalles.Add(new DetalleMovimientoEpp
            {
                IdEpp = detDto.IdEpp,
                Cantidad = detDto.Cantidad
            });
        }

        string semaforo = string.IsNullOrWhiteSpace(dto.SemafotoResultante)
            ? (tipo == "devolucion" ? "Naranja" : "Verde")
            : dto.SemafotoResultante.Trim();

        string semNorm = semaforo.ToLowerInvariant();
        if (semNorm == "naranja" || semNorm == "orange")
            semaforo = "Naranja";
        else if (semNorm == "rojo" || semNorm == "red")
            semaforo = "Rojo";
        else
            semaforo = "Verde";

        movimiento.SemaforoResultante = semaforo;
        trabajador.EstadoSemaforo = semaforo;

        _context.MovimientosEpp.Add(movimiento);
        await _context.SaveChangesAsync();
        await tx.CommitAsync();

        return Ok(new
        {
            movimiento,
            semaforoTrabajador = trabajador.EstadoSemaforo
        });
    }
}

public class CrearMovimientoEppDto
{
    public int IdTrabajador { get; set; }
    public string TipoMovimiento { get; set; } = string.Empty;
    public DateTime FechaMovimiento { get; set; }
    public string FirmaConstancia { get; set; } = string.Empty;
    public string? SemafotoResultante { get; set; }
    public List<DetalleMovimientoDto> Detalles { get; set; } = new();
}

public class DetalleMovimientoDto
{
    public int IdEpp { get; set; }
    public int Cantidad { get; set; }
}