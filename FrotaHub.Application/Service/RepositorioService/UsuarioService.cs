using FrotaHub.Application.DTOs.UsuarioDto;
using FrotaHub.Application.Service.InterfaceService;
using FrotaHub.Domain.Interface;
using FrotaHub.Domain.Models;
using FrotaHub.Exception;

namespace FrotaHub.Application.Service.RepositorioService;
public class UsuarioService : IUsuarioService
{
    private readonly IUsuarioInterface _repositorio;
    private readonly ITokenService _token;

    public UsuarioService(IUsuarioInterface repositorio, ITokenService token)
    {
        _repositorio = repositorio;
        _token = token;
    }

    public async Task<Usuario?> BuscarPorEmailAsync(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentNullException(nameof(email), "Dados invalidos");

        Usuario? usuario = await _repositorio.BuscarPorEmailAsync(email);

        if (usuario == null)
            return null;

        return usuario;
    }

    public async Task<string> Login(LoginRequest loginRequest)
    {
        if (loginRequest == null)
            throw new ArgumentNullException(nameof(loginRequest), "Dados invalidos");

        Usuario? usuario = await BuscarPorEmailAsync(loginRequest.Email);

        if(usuario == null)
            throw new UnauthorizedException("Email ou senha invalidas, tente novamente");

        if (!usuario.VerificarSenha(loginRequest.Senha))
            throw new UnauthorizedException("Email ou senha invalidas, tente novamente");

        return _token.GerarToken(usuario);

    }

    public async Task ValidarEmailDisponivelAsync(string email, int id)
    {
        if (email == null)
            throw new ArgumentNullException(nameof(email), "Dados invalidos");

        if (await _repositorio.ValidarEmailDisponivelAsync(email, id))
            throw new ConflictException("Email ou senha invalidas, tente novamente");
    }
}
