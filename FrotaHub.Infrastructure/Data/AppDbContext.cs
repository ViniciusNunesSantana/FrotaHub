using FrotaHub.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FrotaHub.Infrastructure.Data;
public class AppDbContext : DbContext
{
	public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
	{}

	public DbSet<Veiculo> Veiculos { get; set; }
	public DbSet<Motorista> Motoristas { get; set; }
	public DbSet<Viagem> Viagens { get; set; }
	public DbSet<Admin> Admins { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
		modelBuilder.Entity<Veiculo>()
			.HasMany(v => v.Viagens)
			.WithOne(v => v.Veiculo)
			.HasForeignKey(v => v.VeiculoId)
			.OnDelete(DeleteBehavior.Restrict);

		modelBuilder.Entity<Motorista>()
			.HasMany(v => v.Viagens)
			.WithOne(m => m.Motorista)
			.HasForeignKey(v => v.MotoristaId)
			.OnDelete(DeleteBehavior.Restrict);

        base.OnModelCreating(modelBuilder);
    }
}
