using FrotaHub.Application.DTOs.UsuarioDto;
using FrotaHub.Domain.Models;

namespace FrotaHub.Application.Service.InterfaceService;
public interface IUsuarioService
{
    Task<Usuario?> BuscarPorEmailAsync(string email);
    Task ValidarEmailDisponivelAsync(string email, int id);
    Task<string> Login(LoginRequest loginRequest);
}
