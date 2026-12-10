using FrotaHub.Application.DTOs.UsuarioDto;
using FrotaHub.Application.Service.InterfaceService;
using Microsoft.AspNetCore.Mvc;

namespace FrotaHub.Web.Controllers;
[Route("[controller]")]
[ApiController]
public class UsuariosController : ControllerBase
{
    private readonly IUsuarioService _usuarioService;

    public UsuariosController(IUsuarioService usuarioService)
    {
        _usuarioService = usuarioService;
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginRequest loginRequest)
    {
        string login = await _usuarioService.Login(loginRequest);
        return Ok(login);
    }
}
