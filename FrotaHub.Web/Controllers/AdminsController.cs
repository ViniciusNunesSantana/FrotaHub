using FrotaHub.Application.DTOs.AdminDto;
using FrotaHub.Application.Service.InterfaceService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FrotaHub.Web.Controllers;
[Route("[controller]")]
[ApiController]
public class AdminsController : ControllerBase
{
    private readonly IAdminService _adminService;

    public AdminsController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<AdminResponse>>> BuscarTodos(int page = 1, int pageSize = 10)
    {
        IEnumerable<AdminResponse> admins = await _adminService.BuscarTodosAdmins(page, pageSize);
        return Ok(admins);
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<AdminResponse>> Buscar(int id)
    {
        AdminResponse? admin = await _adminService.BuscarAdmin(id);
        return Ok(admin);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Adicionar(AdminRequest adminRequest)
    {
        AdminResponse admin = await _adminService.AdicionarAdmin(adminRequest);
        return CreatedAtAction(nameof(Buscar), new { id = admin.Id }, admin);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Atualizar(int id, AdminRequest adminRequest)
    {
        await _adminService.AtualizarAdmin(id, adminRequest);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Apagar(int id)
    {
        await _adminService.ApagarAdmin(id);
        return NoContent();
    }
}
