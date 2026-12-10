using FrotaHub.Application.DTOs.ViagemDto;
using FrotaHub.Application.Service.InterfaceService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FrotaHub.Web.Controllers;
[Route("[controller]")]
[ApiController]
public class ViagensController : ControllerBase
{
    private readonly IViagemService _viagemService;

    public ViagensController(IViagemService viagemService)
    {
        _viagemService = viagemService;
    }

    [HttpGet]
    [Authorize(Roles ="Admin")]
    public async Task<ActionResult<IEnumerable<ViagemResponse>>> BuscarTodasViagens(int page = 1, int pageSize = 10)
    {
        IEnumerable<ViagemResponse> viagens = await _viagemService.BuscarTodasViagens(page, pageSize);
        return Ok(viagens);

    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ViagemResponse>> BuscarViagem(int id)
    {
        ViagemResponse? viagem = await _viagemService.BuscarViagem(id);
        return Ok(viagem);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AdicionarViagem(ViagemRequest viagemRequest)
    {
        ViagemResponse viagem = await _viagemService.AdicionarViagem(viagemRequest);
        return CreatedAtAction(nameof(BuscarViagem), new { id = viagem.Id }, viagem);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AtualizaViagem(int id, ViagemRequest viagemRequest)
    {
        await _viagemService.AtualizarViagem(id, viagemRequest);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ApagarViagem(int id)
    {
        await _viagemService.ApagarViagem(id);
        return NoContent();
    }
}
