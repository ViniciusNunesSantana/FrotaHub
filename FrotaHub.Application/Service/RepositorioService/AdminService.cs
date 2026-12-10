using AutoMapper;
using FrotaHub.Application.DTOs.AdminDto;
using FrotaHub.Application.Service.InterfaceService;
using FrotaHub.Domain.Interface;
using FrotaHub.Domain.Models;
using Microsoft.Extensions.Logging;

namespace FrotaHub.Application.Service.RepositorioService;
public class AdminService : IAdminService
{
    private readonly Interface<Admin> _repositorio;
    private readonly IMapper _mapper;
    private readonly ILogger<AdminService> _logger;
    private readonly IUsuarioService _usuarioService;
    public AdminService(Interface<Admin> repositorio, IMapper mapper, ILogger<AdminService> logger, IUsuarioService usuarioService)
    {
        _repositorio = repositorio;
        _mapper = mapper;
        _logger = logger;
        _usuarioService = usuarioService;
    }

    public async Task<IEnumerable<AdminResponse>> BuscarTodosAdmins(int page, int pageSize)
    {
        if (page < 1)
            page = 1;

        if (pageSize > 50)
            pageSize = 10;

        if (pageSize < 1)
            pageSize = 1;

        IEnumerable<Admin> admins = await _repositorio.BuscarTodosAsync(page, pageSize);

        return _mapper.Map<IEnumerable<AdminResponse>>(admins);
    }

    public async Task<AdminResponse?> BuscarAdmin(int id)
    {
        if (id == 0)
        {
            _logger.LogWarning("Id veio 0");
            throw new ArgumentOutOfRangeException(nameof(id), "Admin nao encontrado");
        }

        Admin? admin = await _repositorio.BuscarAsync(id);

        if (admin == null)
            throw new KeyNotFoundException("Admin nao encontrado");

        return _mapper.Map<AdminResponse>(admin);
    }

    public async Task<AdminResponse> AdicionarAdmin(AdminRequest adminRequest)
    {
        if (adminRequest == null)
        {
            _logger.LogWarning("Dados Incompletos ou nao preenchidos");
            throw new ArgumentNullException(nameof(adminRequest), "Dados invalidos");
        }

        try
        {
            _logger.LogInformation("Adicionando admin");

           await _usuarioService.ValidarEmailDisponivelAsync(adminRequest.Email, adminRequest.Id);

            Admin admin = new Admin(adminRequest.Nome, adminRequest.Email, adminRequest.Senha);

            await _repositorio.AdicionarAsync(admin);

            _logger.LogInformation("Admin adicionado");

            return _mapper.Map<AdminResponse>(admin);
        }
        catch (System.Exception ex)
        {
            _logger.LogError(ex, "Erro ao adicionar admin");
            throw;
        }


    }


    public async Task AtualizarAdmin(int id, AdminRequest adminRequest)
    {
        if (id == 0)
        {
            _logger.LogWarning("Id veio 0");
            throw new ArgumentOutOfRangeException(nameof(id), "Admin nao encontrado");
        }


        if (adminRequest == null)
        {
            _logger.LogWarning("Dados Incompletos ou nao preenchidos");
            throw new ArgumentNullException(nameof(adminRequest), "Dados invalidos");
        }


        try
        {
            _logger.LogInformation("Atualizando admin");

            await _usuarioService.ValidarEmailDisponivelAsync(adminRequest.Email, id);

            Admin? admin = await _repositorio.BuscarAsync(id);

            if(admin == null)
                throw new KeyNotFoundException("Admin nao encontrado");

            admin.AtualizarUsuario(adminRequest.Nome, adminRequest.Email, adminRequest.Senha);

            await _repositorio.AtualizarAsync(admin);

            _logger.LogInformation("Admin atualizado");

        }
        catch (System.Exception ex)
        {
            _logger.LogError(ex, "Erro ao atualizar admin");
            throw;
        }
    }
    public async Task ApagarAdmin(int id)
    {
        if (id == 0)
        {
            _logger.LogWarning("Id veio 0");
            throw new ArgumentOutOfRangeException(nameof(id), "Admin nao encontrado");
        }

        Admin? admin = await _repositorio.BuscarAsync(id);

        if (admin == null)
            throw new KeyNotFoundException("Admin nao encontrado");

        await _repositorio.ApagarAsync(admin);

    }

}
