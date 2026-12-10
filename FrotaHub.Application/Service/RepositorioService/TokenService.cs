using FrotaHub.Application.Service.InterfaceService;
using FrotaHub.Domain.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace FrotaHub.Application.Service.RepositorioService;
public class TokenService : ITokenService
{
    private readonly IConfiguration _config;

    public TokenService(IConfiguration config)
    {
        _config = config;
    }

    public string GerarToken(Usuario usuario)
    {
        List<Claim> claims = new List<Claim>();

        if (usuario is Admin)
        {
            claims.Add(new Claim("Nome", usuario.Nome));
            claims.Add(new Claim("email", usuario.Email));
            claims.Add(new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()));
            claims.Add(new Claim(ClaimTypes.Role, "Admin"));
        }
        else if (usuario is Motorista)
        {
            claims.Add(new Claim("Nome", usuario.Nome));
            claims.Add(new Claim("email", usuario.Email));
            claims.Add(new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()));
            claims.Add(new Claim(ClaimTypes.Role, "Motorista"));
        }

        SymmetricSecurityKey chave = new SymmetricSecurityKey
            (
                  Encoding.UTF8.GetBytes(_config["Jwt:Token"]!)
            );

        SigningCredentials credencial = new SigningCredentials
            (
                chave, SecurityAlgorithms.HmacSha256
            );

        var token = new JwtSecurityToken
            (
                claims: claims,
                expires: DateTime.UtcNow.AddDays(1),
                signingCredentials: credencial
            );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
