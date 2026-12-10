using FrotaHub.Domain.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace FrotaHub.Application.DTOs.VeiculoDto;
public class VeiculoRequest
{
    [JsonIgnore]
    public int Id { get; set; }

    [Required(ErrorMessage = "O campo placa é obrigatorio")]
    [StringLength(7, MinimumLength = 7, ErrorMessage = "Placa deve ter 7 caracteres")]
    public string Placa { get; set; } = string.Empty;

    [Required(ErrorMessage = "O campo modelo é obrigatorio")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Modelo deve ter entre {2} a {1} caracteres")]
    public string Modelo { get; set; } = string.Empty;

    [Required(ErrorMessage = "O campo capacidade de carga é obrigatorio")]
    [Range(0.1, 100000.0, ErrorMessage = "A carga deve ser entre 0.1 a 100.000 kg")]
    public double CapacidadeCargaKg { get; set; }

    [Required(ErrorMessage = "O campo status do veiculo é obrigatorio")]
    public StatusVeiculo StatusVeiculos { get; set; }
}
