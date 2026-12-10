using FrotaHub.Application.DTOs.ViagemDto;

namespace FrotaHub.Application.DTOs.VeiculoDto;
public class VeiculoComViagensResponse
{
    public int Id { get; set; }
    public string Modelo { get; set; } = string.Empty;
    public ICollection<ViagemVeiculoResponse> Viagens { get; set; } = new List<ViagemVeiculoResponse>();
}
