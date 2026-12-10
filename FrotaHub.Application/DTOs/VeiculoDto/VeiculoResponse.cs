using FrotaHub.Domain.Models.Enums;

namespace FrotaHub.Application.DTOs.VeiculoDto;
public class VeiculoResponse
{
    public int Id { get; set; }
    public string Placa { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public double CapacidadeCargaKg { get; set; }
    public StatusVeiculo StatusVeiculos { get; set; }
}
