using FrotaHub.Domain.Interface;
using FrotaHub.Domain.Models;
using FrotaHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FrotaHub.Infrastructure.Repositorio;
public class ViagemRepositorio : Repositorio<Viagem>, IViagemInterface
{
    public ViagemRepositorio(AppDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Viagem>> BuscarViagens(int page, int pageSize)
    {
        return await _context.Viagens
            .Include(v => v.Motorista)
            .Include(v => v.Veiculo)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    
    }

    public async Task<Viagem?> BuscarViagemComMotoristaEVeiculo(int id)
    {
        return await _context.Viagens
            .Include(v => v.Motorista)
            .Include(v => v.Veiculo)
            .FirstOrDefaultAsync(v => v.Id == id);
    }

    public async Task<bool> VerificarSeVeiculoTemViagem(int id)
    {
        return await _context.Viagens
            .AnyAsync(v => v.VeiculoId == id);
    }

    public async Task<bool> VerificarSeMotoristaTemViagem(int id)
    {
        return await _context.Viagens
                    .AnyAsync(v => v.MotoristaId == id);
    }
}
