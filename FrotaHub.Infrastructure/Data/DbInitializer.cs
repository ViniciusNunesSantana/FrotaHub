using FrotaHub.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace FrotaHub.Infrastructure.Data;
public class DbInitializer
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _config;

    public DbInitializer(AppDbContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    public async Task InitializeAsync()
    {
        if (await _context.Admins.AnyAsync())
            return;

        string? nome = _config["AdminInicial:Nome"];
        string? email = _config["AdminInicial:Email"];
        string? senha = _config["AdminInicial:Senha"];

        if (string.IsNullOrWhiteSpace(nome) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(senha))
        {
            throw new InvalidOperationException("As configurações do Admin inicial são inválidas.");
        }

        Admin admin = new Admin(nome, email, senha);

        await _context.Admins.AddAsync(admin);
        await _context.SaveChangesAsync();

    }
}
