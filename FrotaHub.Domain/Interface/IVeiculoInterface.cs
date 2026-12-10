using FrotaHub.Domain.Models;

namespace FrotaHub.Domain.Interface;
public interface IVeiculoInterface : Interface<Veiculo>
{
    Task<bool> VerificarPlaca(string placa, int id);
    Task<Veiculo?> VeiculoEViagens(int id);
}
