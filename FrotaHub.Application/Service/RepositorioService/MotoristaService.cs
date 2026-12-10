using AutoMapper;
using FrotaHub.Application.DTOs.MotoristaDto;
using FrotaHub.Application.Service.InterfaceService;
using FrotaHub.Domain.Interface;
using FrotaHub.Domain.Models;
using FrotaHub.Domain.Models.Enums;
using FrotaHub.Exception;
using Microsoft.Extensions.Logging;

namespace FrotaHub.Application.Service.RepositorioService;
public class MotoristaService : IMotoristaService
{

    private readonly Interface<Motorista> _repositorio;
    private readonly IMapper _mapper;
    private readonly IMotoristaInterface _motorista;
    private readonly ILogger<MotoristaService> _logger;
    private readonly IViagemInterface _viagem;
    private readonly IUsuarioService _usuario;
    public MotoristaService(Interface<Motorista> repositorio, IMapper mapper, IMotoristaInterface motorista, ILogger<MotoristaService> logger, IViagemInterface viagem, IUsuarioService usuario)
    {
        _repositorio = repositorio;
        _mapper = mapper;
        _motorista = motorista;
        _logger = logger;
        _viagem = viagem;
        _usuario = usuario;
    }

    public async Task<IEnumerable<MotoristaResponse>> BuscarTodosMotoristas(int page, int pageSize)
    {
        if (page < 1)
            page = 1;

        if (pageSize > 50)
            pageSize = 10;

        if (pageSize < 1)
            pageSize = 1;

        IEnumerable<Motorista> motoristas = await _repositorio.BuscarTodosAsync(page, pageSize);

        return _mapper.Map<IEnumerable<MotoristaResponse>>(motoristas);
    }

    public async Task<MotoristaResponse?> BuscarMotorista(int id)
    {
        if (id == 0)
        {
            _logger.LogWarning("Id veio 0");
            throw new ArgumentOutOfRangeException(nameof(id), "Motorista nao encontrado");
        }

        Motorista? motorista = await _repositorio.BuscarAsync(id);

        if (motorista == null)
            throw new KeyNotFoundException("Motorista nao encontrado");

        return _mapper.Map<MotoristaResponse>(motorista);
    }

    public async Task<MotoristaComViagensResponse> BuscarMotoristaEViagens(int id)
    {
        if (id == 0)
        {
            _logger.LogWarning("Id veio 0");
            throw new ArgumentOutOfRangeException(nameof(id), "Motorista nao encontrado");
        }

        Motorista? motorista = await _motorista.MotoristaEViagens(id);

        if (motorista == null)
            throw new KeyNotFoundException("Motorista nao encontrado");

        return _mapper.Map<MotoristaComViagensResponse>(motorista);
    }

    public async Task<MotoristaHistorico> BuscarHistorico(string cnh, int usuarioId, bool admin)
    {
        if (cnh == null)
        {
            _logger.LogWarning("Cnh veio nula");
            throw new ArgumentException("Cnh invalida");
        }

        Motorista? motorista = await _motorista.BuscarHistorico(cnh);

        if (motorista == null)
            throw new KeyNotFoundException("Cnh nao encontrada");

        if (!admin) 
        {
            if (usuarioId <= 0)
                throw new ArgumentOutOfRangeException(nameof(usuarioId), "Id do usuario invalido");

            if (motorista.Id != usuarioId)
                throw new UnauthorizedAccessException("Somente o dono dessa cnh pode ver o historico de viagens");
        }

        return _mapper.Map<MotoristaHistorico>(motorista);

    }

    public async Task<MotoristaResponse> AdicionarMotorista(MotoristaRequest motoristaRequest)
    {
        if (motoristaRequest == null)
        {
            _logger.LogWarning("Dados incompletos");
            throw new ArgumentNullException(nameof(motoristaRequest), "Dados invalidos");
        }

        try
        {
            _logger.LogInformation("Criando motorista");


            await _usuario.ValidarEmailDisponivelAsync(motoristaRequest.Email, motoristaRequest.Id);

            Motorista motorista = new Motorista(motoristaRequest.Nome, motoristaRequest.Email, motoristaRequest.Senha, motoristaRequest.NumeroCnh, motoristaRequest.StatusMotorista);

            if (await _motorista.VerificarCNH(motorista.NumeroCnh, motorista.Id))
                throw new ArgumentException("Essa cnh ja foi cadastrada");

            await _repositorio.AdicionarAsync(motorista);

            _logger.LogInformation("Motorista criado com sucesso");

            return _mapper.Map<MotoristaResponse>(motorista);
        }
        catch (System.Exception ex)
        {
            _logger.LogError(ex, "Erro ao criar motorista. Dados incompletos");
            throw;
        }
    }

    public async Task AtualizarMotorista(int id, MotoristaRequest motoristaRequest, int usuarioId)
    {
        if (id == 0)
        {
            _logger.LogWarning("Id veio 0");
            throw new ArgumentOutOfRangeException(nameof(id),"Motorista nao encontrado");
        }

        if(motoristaRequest == null)
        {
            _logger.LogWarning("Dados invalidos");
            throw new ArgumentNullException(nameof(motoristaRequest), "Dados incompletos ou invalidos");
        }


        try
        {
            _logger.LogInformation("Atualizando motorista");

            await _usuario.ValidarEmailDisponivelAsync(motoristaRequest.Email, id);

            if (motoristaRequest == null)
                throw new ArgumentNullException(nameof(motoristaRequest), "Dados invalidos");

            Motorista? motorista = await _repositorio.BuscarAsync(id);

            if (motorista == null)
                throw new KeyNotFoundException("Motorista nao encontrado");

            if (motorista.Id != usuarioId)
                throw new UnauthorizedAccessException("Nao pode atualizar uma conta que nao seja a sua.");

            if (await _motorista.VerificarCNH(motoristaRequest.NumeroCnh, motorista.Id))
                throw new ArgumentException("Essa cnh ja foi cadastrada");

            motorista.AtualizarCnh(motoristaRequest.NumeroCnh);

            motorista.AtualizarUsuario(motoristaRequest.Nome, motoristaRequest.Email, motoristaRequest.Senha);

            await _repositorio.AtualizarAsync(motorista);

            _logger.LogInformation("Motorista atualizado com sucesso");

        }
        catch(System.Exception ex)
        {
            _logger.LogError(ex, "Erro ao atualizar motorista. Dados incompletos");
            throw;
        }
    }

    public async Task<MotoristaResponse> AtualizarMotoristaStatus(int id, StatusMotorista statusMotorista)
    {
        if (id == 0)
        {
            _logger.LogWarning("Id veio 0");
            throw new ArgumentOutOfRangeException(nameof(id), "Motorista nao encontrado");
        }


        try
        {
            _logger.LogInformation("Atualizando status do motorista");

            Motorista? motorista = await _motorista.BuscarAsync(id);

            if (motorista == null)
                throw new KeyNotFoundException("Motorista nao encontrado");

            motorista.AlterarStatus(statusMotorista);

            await _motorista.AtualizarAsync(motorista);

            _logger.LogInformation("Status do motorista atualizado com sucesso");

            return _mapper.Map<MotoristaResponse>(motorista);
        }
        catch (System.Exception ex)
        {
            _logger.LogError(ex, "Erro ao atualizar o status do motorista");
            throw;
        }
    }

    public async Task ApagarMotorista(int id)
    {
        if (id == 0)
        {
            _logger.LogWarning("Id veio 0");
            throw new ArgumentOutOfRangeException(nameof(id), "Motorista nao encontrado");
        }

        try
        {
            _logger.LogInformation("Apagando motorista");

            Motorista? motorista = await _repositorio.BuscarAsync(id);

            if (motorista == null)
                throw new KeyNotFoundException("Motorista nao encontrado");

            bool motoristaPossuiViagens = await _viagem.VerificarSeMotoristaTemViagem(motorista.Id);

            if (motoristaPossuiViagens)
                throw new ArgumentException("Nao pode apagar motorista com viagens");

            await _repositorio.ApagarAsync(motorista);

            _logger.LogInformation("Motorista apagado com sucesso");


        }
        catch(System.Exception ex)
        {
            _logger.LogError(ex, "Erro ao apagar motorista.");
            throw;
        }
    }

}
