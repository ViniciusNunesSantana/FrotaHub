namespace FrotaHub.Application.DTOs.ViagemDto;
public class ViagemResponse
{
    public int Id { get; set; }
    public int VeiculoId { get; set; }
    public string ModeloVeiculo { get; set; }
    public int MotoristaId { get; set; }
    public string NomeMotorista { get; set; }
    public string CidadeDestino { get; set; } = string.Empty;
    public double PesoCargaKg { get; set; }
    public double CapacidadeCargaVeiculo { get; set; }
    public DateTime DataViagem { get; set; }
    public decimal ValorAdiantamento { get; set; }
}
