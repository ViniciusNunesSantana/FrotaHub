using FrotaHub.Application.DTOs.ViagemDto;

namespace FrotaHub.Application.DTOs.MotoristaDto;
public class MotoristaHistorico
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public int QuantidadeViagens { get; set; }
    public ICollection<ViagemMotoristaResponse> Viagens { get; set; } = new List<ViagemMotoristaResponse>();

}
