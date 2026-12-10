using FrotaHub.Domain.Interface;
using FrotaHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FrotaHub.Infrastructure.Repositorio;
public class Repositorio<T> : Interface<T> where T : class
{
    protected AppDbContext _context;

    public Repositorio(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<T>> BuscarTodosAsync(int page, int pageSize)
    {
        return await _context.Set<T>()
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<T?> BuscarAsync(int id)
    {
        return await _context.Set<T>().FindAsync(id);
    }

    public async Task<T> AdicionarAsync(T entity)
    {
        await _context.Set<T>().AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task ApagarAsync(T entity)
    {
        _context.Set<T>().Remove(entity);
        await _context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(T entity)
    {
        _context.Set<T>().Update(entity);
        await _context.SaveChangesAsync();
    }
 
}
