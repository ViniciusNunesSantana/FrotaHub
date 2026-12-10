namespace FrotaHub.Application.DTOs.ViagemDto;
public class ViagemVeiculoResponse
{
    public int Id { get; set; }
    public int MotoristaId { get; set; }
    public string NomeMotorista { get; set; }
    public string CidadeDestino { get; set; } = string.Empty;
    public double PesoCargaKg { get; set; }
    public double CapacidadeCargaVeiculo { get; set; }
    public DateTime DataViagem { get; set; }
    public decimal ValorAdiantamento { get; set; }
}
