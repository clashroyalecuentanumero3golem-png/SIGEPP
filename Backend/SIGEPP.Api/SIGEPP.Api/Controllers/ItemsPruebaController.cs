using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIGEPP.Api.Data;
using SIGEPP.Api.Models;

namespace SIGEPP.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ItemsPruebaController : ControllerBase
{
    private readonly AppDbContext _context;

    public ItemsPruebaController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ItemPrueba>>> GetAll()
    {
        return await _context.ItemsPrueba.ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<ItemPrueba>> Create(ItemPrueba item)
    {
        _context.ItemsPrueba.Add(item);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAll), new { id = item.Id }, item);
    }
}
