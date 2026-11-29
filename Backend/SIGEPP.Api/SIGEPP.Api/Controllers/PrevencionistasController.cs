using Microsoft.AspNetCore.Identity;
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
    private readonly PasswordHasher<Prevencionista> _passwordHasher = new();

    public PrevencionistasController(AppDbContext context)
    {
        _context = context;
    }

    public record RegistroPrevencionistaDto(
        int? IdObra,
        string? CodigoUnico,
        string Rut,
        string Nombre,
        string Password
    );

    public record LoginPrevencionistaDto(
        string Rut,
        string Password
    );

    public record CambiarObraDto(
        int IdPrevencionista,
        string CodigoUnico
    );

    public record CambiarPasswordDto(
        int IdPrevencionista,
        string PasswordActual,
        string NuevaPassword
    );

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
        var p = await _context.Prevencionistas
            .Include(x => x.Obra)
            .FirstOrDefaultAsync(x => x.IdPrevencionista == id);

        if (p == null)
            return NotFound(new { mensaje = "Prevencionista no encontrado." });

        return Ok(new
        {
            p.IdPrevencionista,
            p.IdObra,
            nombreObra = p.Obra?.NombreObra,
            codigoUnico = p.Obra?.CodigoUnico,
            p.Rut,
            p.Nombre
        });
    }

    // POST: api/prevencionistas
    [HttpPost]
    public async Task<ActionResult<object>> CrearPrevencionista([FromBody] RegistroPrevencionistaDto dto)
    {
        var rutNormalizado = NormalizarRut(dto.Rut);
        if (string.IsNullOrWhiteSpace(rutNormalizado) ||
            string.IsNullOrWhiteSpace(dto.Nombre) ||
            string.IsNullOrWhiteSpace(dto.Password))
        {
            return BadRequest(new { mensaje = "Debe completar RUT, nombre y contraseña." });
        }

        Obra? obra = null;

        if (!string.IsNullOrWhiteSpace(dto.CodigoUnico))
        {
            var codigo = dto.CodigoUnico.Trim();
            obra = await _context.Obras.FirstOrDefaultAsync(o => o.CodigoUnico == codigo);
            if (obra == null)
                return BadRequest(new { mensaje = "El código único de obra no existe." });
        }
        else if (dto.IdObra.HasValue)
        {
            obra = await _context.Obras.FindAsync(dto.IdObra.Value);
            if (obra == null)
                return BadRequest(new { mensaje = "La obra indicada no existe." });
        }
        else
        {
            return BadRequest(new { mensaje = "Debe indicar un código único de obra o un IdObra válido." });
        }

        var prevencionistas = await _context.Prevencionistas.ToListAsync();
        bool rutDuplicado = prevencionistas.Any(p => NormalizarRut(p.Rut) == rutNormalizado);
        if (rutDuplicado)
            return BadRequest(new { mensaje = "Ya existe una cuenta registrada con ese RUT." });

        var nuevo = new Prevencionista
        {
            IdObra = obra.IdObra,
            Rut = dto.Rut.Trim(),
            Nombre = dto.Nombre.Trim()
        };

        nuevo.ClaveHash = _passwordHasher.HashPassword(nuevo, dto.Password);

        _context.Prevencionistas.Add(nuevo);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetPrevencionista), new { id = nuevo.IdPrevencionista }, new
        {
            nuevo.IdPrevencionista,
            nuevo.IdObra,
            nombreObra = obra.NombreObra,
            codigoUnico = obra.CodigoUnico,
            nuevo.Rut,
            nuevo.Nombre
        });
    }

    // POST: api/prevencionistas/login
    [HttpPost("login")]
    public async Task<ActionResult<object>> Login([FromBody] LoginPrevencionistaDto dto)
    {
        var rutNormalizado = NormalizarRut(dto.Rut);
        if (string.IsNullOrWhiteSpace(rutNormalizado) || string.IsNullOrWhiteSpace(dto.Password))
            return BadRequest(new { mensaje = "Debe ingresar RUT y contraseña." });

        var candidatos = await _context.Prevencionistas
            .Include(p => p.Obra)
            .ToListAsync();

        var prevencionista = candidatos.FirstOrDefault(p => NormalizarRut(p.Rut) == rutNormalizado);
        if (prevencionista == null || string.IsNullOrWhiteSpace(prevencionista.ClaveHash))
            return Unauthorized(new { mensaje = "RUT o contraseña incorrectos." });

        PasswordVerificationResult resultado;
        try
        {
            resultado = _passwordHasher.VerifyHashedPassword(
                prevencionista,
                prevencionista.ClaveHash,
                dto.Password
            );
        }
        catch (FormatException)
        {
            return Unauthorized(new { mensaje = "RUT o contraseña incorrectos." });
        }

        if (resultado == PasswordVerificationResult.Failed)
            return Unauthorized(new { mensaje = "RUT o contraseña incorrectos." });

        return Ok(new
        {
            prevencionista.IdPrevencionista,
            prevencionista.IdObra,
            nombreObra = prevencionista.Obra?.NombreObra,
            codigoUnico = prevencionista.Obra?.CodigoUnico,
            prevencionista.Rut,
            prevencionista.Nombre
        });
    }

    // POST: api/prevencionistas/cambiar-obra
    [HttpPost("cambiar-obra")]
    public async Task<ActionResult<object>> CambiarObra([FromBody] CambiarObraDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.CodigoUnico))
            return BadRequest(new { mensaje = "Debe ingresar un código único de obra." });

        var prevencionista = await _context.Prevencionistas.FindAsync(dto.IdPrevencionista);
        if (prevencionista == null)
            return NotFound(new { mensaje = "Prevencionista no encontrado." });

        var codigo = dto.CodigoUnico.Trim();
        var obra = await _context.Obras.FirstOrDefaultAsync(o => o.CodigoUnico == codigo);
        if (obra == null)
            return BadRequest(new { mensaje = "El código único de obra no existe." });

        prevencionista.IdObra = obra.IdObra;
        await _context.SaveChangesAsync();

        return Ok(new
        {
            prevencionista.IdPrevencionista,
            prevencionista.IdObra,
            nombreObra = obra.NombreObra,
            codigoUnico = obra.CodigoUnico,
            prevencionista.Rut,
            prevencionista.Nombre
        });
    }

    // POST: api/prevencionistas/cambiar-password
    [HttpPost("cambiar-password")]
    public async Task<IActionResult> CambiarPassword([FromBody] CambiarPasswordDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.PasswordActual) || string.IsNullOrWhiteSpace(dto.NuevaPassword))
            return BadRequest(new { mensaje = "Debe ingresar la contraseña actual y la nueva contraseña." });

        if (dto.NuevaPassword.Length < 6)
            return BadRequest(new { mensaje = "La nueva contraseña debe tener al menos 6 caracteres." });

        var prevencionista = await _context.Prevencionistas.FindAsync(dto.IdPrevencionista);
        if (prevencionista == null)
            return NotFound(new { mensaje = "Prevencionista no encontrado." });

        if (string.IsNullOrWhiteSpace(prevencionista.ClaveHash))
            return BadRequest(new { mensaje = "La cuenta no tiene una contraseña válida configurada." });

        var verificacion = _passwordHasher.VerifyHashedPassword(
            prevencionista,
            prevencionista.ClaveHash,
            dto.PasswordActual);

        if (verificacion == PasswordVerificationResult.Failed)
            return BadRequest(new { mensaje = "La contraseña actual es incorrecta." });

        prevencionista.ClaveHash = _passwordHasher.HashPassword(prevencionista, dto.NuevaPassword);
        await _context.SaveChangesAsync();

        return Ok(new { mensaje = "Contraseña actualizada correctamente." });
    }

    private static string NormalizarRut(string? rut)
    {
        if (string.IsNullOrWhiteSpace(rut))
            return string.Empty;

        return rut.Replace(".", "")
                  .Replace("-", "")
                  .Replace(" ", "")
                  .Trim()
                  .ToUpperInvariant();
    }
}