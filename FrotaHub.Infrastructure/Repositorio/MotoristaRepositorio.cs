using FrotaHub.Domain.Interface;
using FrotaHub.Domain.Models;
using FrotaHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FrotaHub.Infrastructure.Repositorio;
public class MotoristaRepositorio : Repositorio<Motorista>, IMotoristaInterface
{
    public MotoristaRepositorio(AppDbContext context) : base(context)
    {
    }

    public async Task<Motorista?> BuscarHistorico(string cnh)
    {
        return await _context.Motoristas
             .Include(v => v.Viagens)
               .ThenInclude(v => v.Veiculo)
             .FirstOrDefaultAsync(c => c.NumeroCnh == cnh);
    }

    public async Task<Motorista?> MotoristaEViagens(int id)
    {
        return await _context.Motoristas
            .Include(m => m.Viagens)
              .ThenInclude(v => v.Veiculo)
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<bool> VerificarCNH(string cnh, int id)
    {
        return await _context.Motoristas.AnyAsync(c => c.NumeroCnh == cnh && c.Id != id);
    }
}
