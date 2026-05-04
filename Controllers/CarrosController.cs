using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LocadoraVeiculos.Data;
using LocadoraVeiculos.Models;

namespace LocadoraVeiculos.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CarrosController : ControllerBase
{
    private readonly AppDbContext _context;

    public CarrosController(AppDbContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Carro>>> GetCarros()
        => await _context.Carros.ToListAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<Carro>> GetCarro(int id)
    {
        var carro = await _context.Carros.FindAsync(id);

        return carro is null
            ? NotFound(new { mensagem = "Carro não encontrado." })
            : Ok(carro);
    }

    [HttpPost]
    public async Task<ActionResult<Carro>> PostCarro(Carro carro)
    {
        try
        {
            _context.Carros.Add(carro);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCarro), new { id = carro.Id }, carro);
        }
        catch (Exception ex)
        {
            return BadRequest(new { erro = "Falha ao cadastrar carro.", detalhes = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutCarro(int id, Carro carro)
    {
        if (id != carro.Id)
            return BadRequest(new { mensagem = "IDs não conferem." });

        _context.Entry(carro).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Carros.Any(e => e.Id == id)) return NotFound();
            throw;
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCarro(int id)
    {
        var carro = await _context.Carros.FindAsync(id);

        if (carro is null) return NotFound();

        _context.Carros.Remove(carro);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}