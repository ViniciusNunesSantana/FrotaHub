using FrotaHub.Domain.Interface;
using FrotaHub.Domain.Models;
using FrotaHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FrotaHub.Infrastructure.Repositorio;
public class UsuarioRepositorio : Repositorio<Usuario>, IUsuarioInterface
{
    public UsuarioRepositorio(AppDbContext context) : base(context)
    {
    }

    public async Task<Usuario?> BuscarPorEmailAsync(string email)
    {
       return await _context.Usuarios.FirstOrDefaultAsync(e => e.Email == email);
    }

    public async Task<bool> ValidarEmailDisponivelAsync(string email, int id)
    {
        return await _context.Usuarios.AnyAsync(e => e.Email == email && e.Id != id);
    }
}
