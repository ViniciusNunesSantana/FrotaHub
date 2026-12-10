using FrotaHub.Domain.Models.Enums;
using System.Numerics;
using System.Reflection;

namespace FrotaHub.Domain.Models;
public class Veiculo
{
    public int Id { get; private set; }
    public string Placa { get; private set; } = string.Empty;
    public string Modelo { get; private set; } = string.Empty;
    public double CapacidadeCargaKg { get; private set; }
    public StatusVeiculo StatusVeiculos { get; private set; }
    public ICollection<Viagem> Viagens { get; private set; } = new List<Viagem>();

    public Veiculo(string placa, string modelo, double capacidadeCargaKg, StatusVeiculo statusVeiculos)
    {
        if (string.IsNullOrWhiteSpace(placa))
            throw new ArgumentException("Placa invalida", nameof(placa));

        if (string.IsNullOrWhiteSpace(modelo))
            throw new ArgumentException("Modelo invalido", nameof(modelo));

        if (capacidadeCargaKg <= 0)
            throw new ArgumentOutOfRangeException(nameof(capacidadeCargaKg), "capacidade nao pode ser 0 ou abaixo");

        if(!Enum.IsDefined(typeof(StatusVeiculo), statusVeiculos))
            throw new ArgumentOutOfRangeException(nameof(statusVeiculos), "Status de veiculo invalido");

        Placa = placa;
        Modelo = modelo;
        CapacidadeCargaKg = capacidadeCargaKg;
        StatusVeiculos = statusVeiculos;
    }

    public void AlterarVeiculo(string placa, string modelo, double capacidadeCargaKg)
    {

        if (string.IsNullOrWhiteSpace(placa))
            throw new ArgumentException("Placa invalida", nameof(placa));

        if (string.IsNullOrWhiteSpace(modelo))
            throw new ArgumentException("Modelo invalido", nameof(modelo));

        if (capacidadeCargaKg <= 0)
            throw new ArgumentOutOfRangeException(nameof(capacidadeCargaKg), "capacidade nao pode ser 0 ou abaixo");

        Placa = placa;
        Modelo = modelo;
        CapacidadeCargaKg = capacidadeCargaKg;
    }
    
    public void AlterarStatus(StatusVeiculo statusVeiculos)
    {
        if (!Enum.IsDefined(typeof(StatusVeiculo), statusVeiculos))
            throw new ArgumentOutOfRangeException(nameof(statusVeiculos), "Status de veiculo invalido");

        StatusVeiculos = statusVeiculos;
    }
}
