using AutoMapper;
using FrotaHub.Application.DTOs.MotoristaDto;
using FrotaHub.Application.DTOs.VeiculoDto;
using FrotaHub.Application.DTOs.ViagemDto;
using FrotaHub.Application.Service.InterfaceService;
using FrotaHub.Domain.Interface;
using FrotaHub.Domain.Models;
using FrotaHub.Domain.Models.Enums;
using Microsoft.Extensions.Logging;

namespace FrotaHub.Application.Service.RepositorioService;
public class ViagemService : IViagemService
{
    private readonly Interface<Viagem> _repositorio;
    private readonly IMapper _mapper;
    private readonly IViagemInterface _viagem;
    private readonly IMotoristaService _motorista;
    private readonly IVeiculoService _veiculo;
    private readonly ILogger<ViagemService> _logger;

    public ViagemService(Interface<Viagem> repositorio, IMapper mapper, IMotoristaService motorista, IVeiculoService veiculo, IViagemInterface viagem, ILogger<ViagemService> logger)
    {
        _repositorio = repositorio;
        _mapper = mapper;
        _motorista = motorista;
        _veiculo = veiculo;
        _viagem = viagem;
        _logger = logger;
    }

    public async Task<IEnumerable<ViagemResponse>> BuscarTodasViagens(int page, int pageSize)
    {
        if (page < 1)
            page = 1;

        if (pageSize > 50)
            pageSize = 50;

        if (pageSize < 1)
            pageSize = 1;

        IEnumerable<Viagem> viagens = await _viagem.BuscarViagens(page, pageSize);

        return _mapper.Map<IEnumerable<ViagemResponse>>(viagens);
    }

    public async Task<ViagemResponse?> BuscarViagem(int id)
    {
        if (id == 0)
        {
            _logger.LogWarning("Id veio 0");
            throw new ArgumentOutOfRangeException(nameof(id), "Viagem nao encontrada");
        }
        Viagem? viagem = await _viagem.BuscarViagemComMotoristaEVeiculo(id);

        if (viagem == null)
            throw new KeyNotFoundException("Viagem nao encontrada");

        return _mapper.Map<ViagemResponse>(viagem);
    }

    public async Task<ViagemResponse> AdicionarViagem(ViagemRequest viagemRequest)
    {
        if (viagemRequest == null)
        {
            _logger.LogWarning("Dados incompletos");
            throw new ArgumentNullException(nameof(viagemRequest), "Dados invalidos");
        }

        try
        {
            _logger.LogInformation("Criando viagem");

            MotoristaResponse? motorista = await _motorista.BuscarMotorista(viagemRequest.MotoristaId);

            if (motorista == null)
                throw new KeyNotFoundException("Motorista nao existe");

            VeiculoResponse? veiculo = await _veiculo.BuscarVeiculo(viagemRequest.VeiculoId);

            if (veiculo == null)
                throw new KeyNotFoundException("Veiculo nao existe");

            if (veiculo.StatusVeiculos != StatusVeiculo.Disponivel)
                throw new InvalidOperationException("Veiculo indisponivel no momento");

            if (motorista.StatusMotorista == StatusMotorista.Inativo)
                throw new InvalidOperationException("Motorista indisponivel no momento");


            if (viagemRequest.PesoCargaKg > veiculo.CapacidadeCargaKg)
                throw new ArgumentOutOfRangeException(nameof(viagemRequest.PesoCargaKg), "O peso da carga e maior que a capacidade de carga do caminhão");

            if (viagemRequest.DataViagem < DateTime.Now)
                throw new ArgumentException("Data invalida. Nao pode ser no passado");

            Viagem viagem = new Viagem(viagemRequest.VeiculoId, viagemRequest.MotoristaId, viagemRequest.CidadeDestino,
                                        viagemRequest.PesoCargaKg, viagemRequest.DataViagem, viagemRequest.ValorAdiantamento);

            await _repositorio.AdicionarAsync(viagem);

            _logger.LogInformation("Viagem criado com sucesso");

            return _mapper.Map<ViagemResponse>(viagem);
        }
        catch (System.Exception ex)
        {
            _logger.LogError(ex, "Erro ao criar viagem. Dados incompletos");
            throw;
        }
    }

    public async Task AtualizarViagem(int id, ViagemRequest viagemRequest)
    {
        if (id == 0)
        {
            _logger.LogWarning("Id veio 0");
            throw new ArgumentOutOfRangeException(nameof(id), "Viagem nao encontrada");
        }

        try
        {
            _logger.LogWarning("Atualizando viagem");

            if (viagemRequest == null)
                throw new ArgumentNullException(nameof(viagemRequest), "Dados invalidos");

            Viagem? viagem = await _repositorio.BuscarAsync(id);

            if (viagem == null)
                throw new KeyNotFoundException("Viagem nao encontrada");

            MotoristaResponse? motorista = await _motorista.BuscarMotorista(viagemRequest.MotoristaId);

            if (motorista == null)
                throw new KeyNotFoundException("Motorista nao existe");

            VeiculoResponse? veiculo = await _veiculo.BuscarVeiculo(viagemRequest.VeiculoId);

            if (veiculo == null)
                throw new KeyNotFoundException("Veiculo nao existe");

            if (veiculo.StatusVeiculos != StatusVeiculo.Disponivel)
                throw new InvalidOperationException("Veiculo indisponivel no momento");

            if (motorista.StatusMotorista == StatusMotorista.Inativo)
                throw new InvalidOperationException("Motorista indisponivel no momento");

            if (viagemRequest.PesoCargaKg > veiculo.CapacidadeCargaKg)
                throw new ArgumentOutOfRangeException(nameof(viagemRequest.PesoCargaKg), "O peso da carga e maior que a capacidade de carga do caminhão");

            if (viagemRequest.DataViagem < DateTime.Now)
                throw new ArgumentException("Data invalida. Nao pode ser no passado");

            viagem.AtualizarViagem(viagemRequest.VeiculoId, viagemRequest.MotoristaId, viagemRequest.CidadeDestino,
                                        viagemRequest.PesoCargaKg, viagemRequest.DataViagem, viagemRequest.ValorAdiantamento);

            await _repositorio.AtualizarAsync(viagem);

            _logger.LogInformation("Viagem atualizada com sucesso");

        }
        catch (System.Exception ex)
        {
            _logger.LogError(ex, "Erro ao atualizar viagem. Dados incompletos");
            throw;
        }
    }

    public async Task ApagarViagem(int id)
    {
        if (id == 0)
        {
            _logger.LogWarning("Id veio 0");
            throw new ArgumentOutOfRangeException(nameof(id), "Viagem nao encontrada");
        }

        try
        {
            _logger.LogInformation("Apagando viagem");

            Viagem? viagem = await _repositorio.BuscarAsync(id);

            if (viagem == null)
                throw new KeyNotFoundException("Viagem nao encontrada");

            await _repositorio.ApagarAsync(viagem);

            _logger.LogInformation("Viagem apagado com sucesso");
        }
        catch (System.Exception ex)
        {
            _logger.LogError(ex, "Erro ao apagar viagem. Dados incompletos");
            throw;
        }
    }

}
