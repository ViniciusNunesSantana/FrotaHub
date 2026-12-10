using FrotaHub.Domain.Interface;
using FrotaHub.Domain.Models;
using FrotaHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FrotaHub.Infrastructure.Repositorio;
public class VeiculoRepositorio : Repositorio<Veiculo>, IVeiculoInterface
{
    public VeiculoRepositorio(AppDbContext context) : base(context)
    {
    }

    public async Task<Veiculo?> VeiculoEViagens(int id)
    {
        return await _context.Veiculos
            .Include(v => v.Viagens)
             .ThenInclude(m => m.Motorista)
            .FirstOrDefaultAsync(v => v.Id == id);
    }

    public async Task<bool> VerificarPlaca(string placa, int id)
    {
        return await _context.Veiculos.AnyAsync(p => p.Placa == placa && p.Id != id);
    }
}
