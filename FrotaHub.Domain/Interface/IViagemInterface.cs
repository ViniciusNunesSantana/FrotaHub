using FrotaHub.Domain.Models;

namespace FrotaHub.Domain.Interface;
public interface IViagemInterface : Interface<Viagem>
{
    Task<IEnumerable<Viagem>> BuscarViagens(int page, int pageSize);
    Task<Viagem?> BuscarViagemComMotoristaEVeiculo(int id);
    Task<bool> VerificarSeVeiculoTemViagem(int id);
    Task<bool> VerificarSeMotoristaTemViagem(int id);
}
