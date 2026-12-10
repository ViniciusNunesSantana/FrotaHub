using FrotaHub.Application.DTOs.VeiculoDto;
using FrotaHub.Application.Service.InterfaceService;
using FrotaHub.Application.Service.RepositorioService;
using FrotaHub.Domain.Models.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FrotaHub.Web.Controllers;
[Route("[controller]")]
[ApiController]
public class VeiculosController : ControllerBase
{
    private readonly IVeiculoService _veiculo;

    public VeiculosController(IVeiculoService veiculo)
    {
        _veiculo = veiculo;
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<VeiculoResponse>>> BuscarTodosVeiculos(int page = 1, int pageSize = 10)
    {
        IEnumerable<VeiculoResponse> veiculos = await _veiculo.BuscarTodosVeiculos(page, pageSize);
        return Ok(veiculos);
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<VeiculoResponse>> BuscarVeiculo(int id)
    {
        VeiculoResponse? veiculo = await _veiculo.BuscarVeiculo(id);
        return Ok(veiculo);
    }

    [HttpGet("{id:int}/veiculo_viagens")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<VeiculoComViagensResponse>> BuscarVeiculoEViagens(int id)
    {
        VeiculoComViagensResponse veiculo = await _veiculo.BuscarVeiculoComViagens(id);
        return Ok(veiculo);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AdicionarVeiculo(VeiculoRequest veiculoRequest)
    {
        VeiculoResponse veiculo = await _veiculo.AdicionarVeiculo(veiculoRequest);
        return CreatedAtAction(nameof(BuscarVeiculo), new { id = veiculo.Id }, veiculo);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AtualizarVeiculo(int id, [FromBody] VeiculoRequest veiculoRequest)
    {
        await _veiculo.AtualizarVeiculo(id, veiculoRequest);
        return NoContent();
    }

    [HttpPatch("{id:int}/status_veiculo")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AtualizarStatusVeiculo(int id, StatusVeiculo status)
    {
        await _veiculo.AtualizarVeiculoStatus(id, status);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ApagarVeiculo(int id)
    {
        await _veiculo.ApagarVeiculo(id);
        return NoContent();
    }
}
