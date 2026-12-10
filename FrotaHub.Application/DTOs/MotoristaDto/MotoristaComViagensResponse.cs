using FrotaHub.Application.DTOs.ViagemDto;

namespace FrotaHub.Application.DTOs.MotoristaDto;
public class MotoristaComViagensResponse
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public ICollection<ViagemMotoristaResponse> Viagens { get; set; } = new List<ViagemMotoristaResponse>();
}
