using FrotaHub.Application.DTOs.MotoristaDto;
using FrotaHub.Application.Service.InterfaceService;
using FrotaHub.Domain.Models.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FrotaHub.Web.Controllers;
[Route("[controller]")]
[ApiController]
public class MotoristaController : ControllerBase
{
    private readonly IMotoristaService _motorista;

    public MotoristaController(IMotoristaService motorista)
    {
        _motorista = motorista;
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<MotoristaResponse>>> BuscarTodosMotorista(int page = 1, int pageSize = 10)
    {
        IEnumerable<MotoristaResponse> motoristas = await _motorista.BuscarTodosMotoristas(page, pageSize);
        return Ok(motoristas);
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<MotoristaResponse>> BuscarMotorista(int id)
    {

        MotoristaResponse? motorista = await _motorista.BuscarMotorista(id);
        return Ok(motorista);
    }

    [HttpGet("{id:int}/motorista_viagens")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<MotoristaComViagensResponse>> BuscarMotoristaEViagens(int id)
    {
        MotoristaComViagensResponse motorista = await _motorista.BuscarMotoristaEViagens(id);
        return Ok(motorista);
    }

    [HttpGet("historico")]
    [Authorize(Roles = "Motorista, Admin")]
    public async Task<ActionResult<MotoristaHistorico>> MeuHistorico(string cnh)
    {
        int usuarioId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        bool admin = User.IsInRole("Admin");

        MotoristaHistorico motorista = await _motorista.BuscarHistorico(cnh, usuarioId, admin);
        return Ok(motorista);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AdicionarMotorista(MotoristaRequest motoristaRequest)
    {
        MotoristaResponse motorista = await _motorista.AdicionarMotorista(motoristaRequest);
        return CreatedAtAction(nameof(BuscarMotorista), new { id = motorista.Id }, motorista);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles ="Motorista")]
    public async Task<IActionResult> AtualizarMotorista(int id, [FromBody] MotoristaRequest motoristaRequest)
    {
        int usuarioId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        await _motorista.AtualizarMotorista(id, motoristaRequest, usuarioId);
        return NoContent();
    }

    [HttpPatch("{id:int}/status_motorista")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AtualizarStatusMotorista(int id, StatusMotorista status)
    {
        await _motorista.AtualizarMotoristaStatus(id, status);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ApagarMotorista(int id)
    {
        await _motorista.ApagarMotorista(id);
        return NoContent();
    }
}
