using FrotaHub.Domain.Models;

namespace FrotaHub.Domain.Interface;
public interface IMotoristaInterface : Interface<Motorista>
{
    Task<bool> VerificarCNH(string cnh, int id);
    Task<Motorista?> MotoristaEViagens(int id);
    Task<Motorista?> BuscarHistorico(string cnh);
    
}
