using FrotaHub.Domain.Models;

namespace FrotaHub.Application.Service.InterfaceService;
public interface ITokenService
{
    string GerarToken(Usuario usuario);
}
