using FrotaHub.Application.DTOs.MotoristaDto;
using FrotaHub.Domain.Models.Enums;

namespace FrotaHub.Application.Service.InterfaceService;
public interface IMotoristaService
{
    Task<IEnumerable<MotoristaResponse>> BuscarTodosMotoristas(int page, int pageSize);
    Task<MotoristaResponse?> BuscarMotorista(int id);
    Task<MotoristaComViagensResponse> BuscarMotoristaEViagens(int id);
    Task<MotoristaHistorico> BuscarHistorico(string cnh, int usuarioId, bool admin);
    Task<MotoristaResponse> AdicionarMotorista(MotoristaRequest motoristaRequest);
    Task AtualizarMotorista(int id, MotoristaRequest motoristaRequest, int usuarioId);
    Task<MotoristaResponse> AtualizarMotoristaStatus(int id, StatusMotorista statusMotorista);
    Task ApagarMotorista(int id);
}
