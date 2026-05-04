using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LocadoraVeiculos.Data;
using LocadoraVeiculos.DTOs;

namespace LocadoraVeiculos.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LocacoesController : ControllerBase
{
    private readonly AppDbContext _context;

    public LocacoesController(AppDbContext context) => _context = context;

    [HttpPost("calcular")]
    public async Task<IActionResult> Calcular([FromBody] LocacaoRequest request)
    {
        try
        {
            var carro = await _context.Carros.FindAsync(request.CarroId);

            if (carro is null)
                return NotFound(new { mensagem = $"Carro ID {request.CarroId} não encontrado." });

            int dias = (request.DataFim - request.DataInicio).Days;

            if (dias <= 0)
                return BadRequest(new { mensagem = "A data final deve ser posterior à data inicial." });

            double subtotal = dias * carro.ValorDiaria;

            double percentualDesconto = dias >= 7 ? 10 : dias >= 3 ? 5 : 0;

            double valorDesconto = subtotal * (percentualDesconto / 100.0);
            double valorFinal = subtotal - valorDesconto;

            var response = new LocacaoResponse
            {
                Carro = carro.Modelo,
                Marca = carro.Marca,
                DataInicio = request.DataInicio.ToString("yyyy-MM-dd"),
                DataFim = request.DataFim.ToString("yyyy-MM-dd"),
                ValorDiaria = carro.ValorDiaria,
                Subtotal = subtotal,
                Desconto = $"{percentualDesconto}%",
                ValorFinal = valorFinal
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { erro = "Erro interno ao processar cálculo.", detalhes = ex.Message });
        }
    }
}