using FrotaHub.Domain.Models;

namespace FrotaHub.Domain.Interface;
public interface IUsuarioInterface : Interface<Usuario>
{
    Task<Usuario?> BuscarPorEmailAsync(string email);
    Task<bool> ValidarEmailDisponivelAsync(string email, int id);
}
