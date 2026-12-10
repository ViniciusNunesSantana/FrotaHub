using FrotaHub.Domain.Models;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace FrotaHub.Application.DTOs.ViagemDto;
public class ViagemRequest
{
    [JsonIgnore]
    public int Id { get; set; }

    [Required(ErrorMessage = "O campo id do veiculo é obrigatorio")]
    public int VeiculoId { get; set; }

    [Required(ErrorMessage = "O campo id do veiculo é obrigatorio")]
    public int MotoristaId { get; set; }

    [Required(ErrorMessage = "O campo destino é obrigatorio")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "O destino deve ter entre {2} a {1} caracteres")]
    public string CidadeDestino { get; set; } = string.Empty;

    [Required(ErrorMessage = "O campo capacidade de carga é obrigatorio")]
    [Range(0.1, 100000.0, ErrorMessage = "A carga deve ser entre 0.1 a 100.000 kg")]
    public double PesoCargaKg { get; set; }

    [Required(ErrorMessage = "O campo data da viagem é obrigatorio")]
    public DateTime DataViagem { get; set; }

    [Required(ErrorMessage = "O campo adiantamento é obrigatorio")]
    public decimal ValorAdiantamento { get; set; }
}
