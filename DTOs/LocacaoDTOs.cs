using System.ComponentModel.DataAnnotations;

namespace LocadoraVeiculos.DTOs;

public class LocacaoRequest
{
    [Required(ErrorMessage = "O ID do carro é obrigatório.")]
    public int CarroId { get; set; }

    [Required(ErrorMessage = "A data de início é obrigatória.")]
    public DateTime DataInicio { get; set; }

    [Required(ErrorMessage = "A data de fim é obrigatória.")]
    public DateTime DataFim { get; set; }
}

public class LocacaoResponse
{
    public string Carro { get; set; } = string.Empty;
    public string Marca { get; set; } = string.Empty;
    public string DataInicio { get; set; } = string.Empty;
    public string DataFim { get; set; } = string.Empty;
    public double ValorDiaria { get; set; }
    public double Subtotal { get; set; }
    public string Desconto { get; set; } = string.Empty;    
    public double ValorFinal { get; set; }
}