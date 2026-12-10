using FrotaHub.Application.DTOs.ViagemDto;

namespace FrotaHub.Application.Service.InterfaceService;
public interface IViagemService
{
    Task<IEnumerable<ViagemResponse>> BuscarTodasViagens(int page, int pageSize);
    Task<ViagemResponse?> BuscarViagem(int id);
    Task<ViagemResponse> AdicionarViagem(ViagemRequest viagemRequest);
    Task AtualizarViagem(int id, ViagemRequest viagemRequest);
    Task ApagarViagem(int id);
}
