using FrotaHub.Application.DTOs.MotoristaDto;
using FrotaHub.Application.DTOs.VeiculoDto;
using FrotaHub.Domain.Models.Enums;

namespace FrotaHub.Application.Service.InterfaceService;
public interface IVeiculoService
{
    Task<IEnumerable<VeiculoResponse>> BuscarTodosVeiculos(int page, int pageSize);
    Task<VeiculoResponse?> BuscarVeiculo(int id);
    Task<VeiculoComViagensResponse> BuscarVeiculoComViagens(int id);
    Task<VeiculoResponse> AdicionarVeiculo(VeiculoRequest veiculoRequest);
    Task AtualizarVeiculo(int id, VeiculoRequest veiculoRequest);
    Task<VeiculoResponse> AtualizarVeiculoStatus(int id, StatusVeiculo statusVeiculo);
    Task ApagarVeiculo(int id);
}
