using AutoMapper;
using FrotaHub.Application.DTOs.VeiculoDto;
using FrotaHub.Application.Service.InterfaceService;
using FrotaHub.Domain.Interface;
using FrotaHub.Domain.Models;
using FrotaHub.Domain.Models.Enums;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;

namespace FrotaHub.Application.Service.RepositorioService;
public class VeiculoService : IVeiculoService
{
    private readonly Interface<Veiculo> _repositorio;
    private readonly IMapper _mapper;
    private readonly IVeiculoInterface _veiculo;
    private readonly ILogger<VeiculoService> _logger;
    private readonly IViagemInterface _viagem;
    public VeiculoService(Interface<Veiculo> repositorio, IMapper mapper, IVeiculoInterface veiculo, ILogger<VeiculoService> logger, IViagemInterface viagem)
    {
        _repositorio = repositorio;
        _mapper = mapper;
        _veiculo = veiculo;
        _logger = logger;
        _viagem = viagem;
    }

    public async Task<IEnumerable<VeiculoResponse>> BuscarTodosVeiculos(int page, int pageSize)
    {
        if (page < 1)
            page = 1;

        if (pageSize > 50)
            pageSize = 10;

        if (pageSize < 1)
            pageSize = 1;

        IEnumerable<Veiculo> veiculos = await _repositorio.BuscarTodosAsync(page, pageSize);

        return _mapper.Map<IEnumerable<VeiculoResponse>>(veiculos);
    }

    public async Task<VeiculoResponse?> BuscarVeiculo(int id)
    {
        if (id == 0)
        {
            _logger.LogWarning("Id veio 0");
            throw new ArgumentOutOfRangeException(nameof(id), "Veiculo nao encontrado");
        }

        Veiculo? veiculo = await _repositorio.BuscarAsync(id);

        if (veiculo == null)
            throw new KeyNotFoundException("Veiculo nao encontrado");

        return _mapper.Map<VeiculoResponse>(veiculo);
    }

    public async Task<VeiculoComViagensResponse> BuscarVeiculoComViagens(int id)
    {
        if (id == 0)
        {
            _logger.LogWarning("Id veio 0");
            throw new ArgumentOutOfRangeException(nameof(id), "Veiculo nao encontrado");
        }

        Veiculo? veiculo = await _veiculo.VeiculoEViagens(id);

        if (veiculo == null)
            throw new KeyNotFoundException("Veiculo nao encontrado");

        return _mapper.Map<VeiculoComViagensResponse>(veiculo);
    }

    public async Task<VeiculoResponse> AdicionarVeiculo(VeiculoRequest veiculoRequest)
    {
        if (veiculoRequest == null)
        {
            _logger.LogWarning("Dados incompletos");
            throw new ArgumentNullException(nameof(veiculoRequest), "Dados invalidos");
        }

        try
        {
            _logger.LogInformation("Criando veiculo");

            Veiculo veiculo = new Veiculo(veiculoRequest.Placa, veiculoRequest.Modelo, veiculoRequest.CapacidadeCargaKg, veiculoRequest.StatusVeiculos);

            if (await _veiculo.VerificarPlaca(veiculo.Placa, veiculoRequest.Id))
                throw new ArgumentException("Placa ja foi cadastrada");

            await _repositorio.AdicionarAsync(veiculo);

            _logger.LogInformation("Veiculo criado com sucesso");

            return _mapper.Map<VeiculoResponse>(veiculo);

        }
        catch (System.Exception ex)
        {
            _logger.LogError(ex, "Erro ao criar veiculo, Dados incompletos");
            throw;
        }

    }

    public async Task<VeiculoResponse> AtualizarVeiculoStatus(int id, StatusVeiculo statusVeiculo)
    {
        if (id == 0)
        {
            _logger.LogWarning("Id veio 0");
            throw new ArgumentOutOfRangeException(nameof(id), "Veiculo nao encontrado");
        }

        try
        {
            _logger.LogInformation("Atualizando status do veiculo");

           
            Veiculo? veiculo = await _repositorio.BuscarAsync(id);

            if (veiculo == null)
                throw new KeyNotFoundException("Veiculo nao encontrado");

            veiculo.AlterarStatus(statusVeiculo);

            await _repositorio.AtualizarAsync(veiculo);

            _logger.LogInformation("Status do veiculo atualizado com sucesso");

            return _mapper.Map<VeiculoResponse>(veiculo);
        }
        catch (System.Exception ex)
        {
            _logger.LogError(ex, "Erro ao atualizar status do veiculo. Dados incompletos");
            throw;
        }
    }

    public async Task AtualizarVeiculo(int id, VeiculoRequest veiculoRequest)
    {
        if (id == 0)
        {
            _logger.LogWarning("Id veio 0");
            throw new ArgumentOutOfRangeException(nameof(id), "Veiculo nao encontrado");
        }

        try
        {
            _logger.LogInformation("Atualizando veiculo");

            if (veiculoRequest == null)
                throw new ArgumentNullException(nameof(veiculoRequest), "Dados invalidos");

            Veiculo? veiculo = await _repositorio.BuscarAsync(id);

            if (veiculo == null)
                throw new KeyNotFoundException("Veiculo nao encontrado");

            if (await _veiculo.VerificarPlaca(veiculoRequest.Placa, id))
                throw new ArgumentException("Placa ja foi cadastrada");

            veiculo.AlterarVeiculo(veiculoRequest.Placa, veiculoRequest.Modelo, veiculoRequest.CapacidadeCargaKg);

            await _repositorio.AtualizarAsync(veiculo);

            _logger.LogInformation("Veiculo atualizado com sucesso");

        }
        catch (System.Exception ex)
        {
            _logger.LogError(ex, "Erro ao atualizar veiculo. Dados incompletos");
            throw;
        }

    }

    public async Task ApagarVeiculo(int id)
    {
        if (id == 0)
        {
            _logger.LogWarning("Id veio 0");
            throw new ArgumentOutOfRangeException(nameof(id), "Veiculo nao encontrado");
        }

        try
        {
            _logger.LogInformation("Apagando veiculo");

            Veiculo? veiculo = await _repositorio.BuscarAsync(id);

            if (veiculo == null)
                throw new KeyNotFoundException("Veiculo nao encontrado");

            bool veiculoPossuiViagens = await _viagem.VerificarSeVeiculoTemViagem(veiculo.Id);

            if (veiculoPossuiViagens)
                throw new ArgumentException("Nao pode apagar veiculo com viagens");

            await _repositorio.ApagarAsync(veiculo);

            _logger.LogInformation("Veiculo apagado");

        }
        catch (System.Exception ex)
        {
            _logger.LogError(ex, "Erro ao apagar veiculo.");
            throw;
        }
    }
}
