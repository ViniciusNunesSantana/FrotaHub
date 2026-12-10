using FrotaHub.Application.DTOs.AdminDto;
using FrotaHub.Application.DTOs.MotoristaDto;
using FrotaHub.Domain.Models.Enums;

namespace FrotaHub.Application.Service.InterfaceService;
public interface IAdminService
{
    Task<IEnumerable<AdminResponse>> BuscarTodosAdmins(int page, int pageSize);
    Task<AdminResponse?> BuscarAdmin(int id);
    Task<AdminResponse> AdicionarAdmin(AdminRequest adminRequest);
    Task AtualizarAdmin(int id, AdminRequest adminRequest);
    Task ApagarAdmin(int id);
}
