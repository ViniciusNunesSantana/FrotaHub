namespace FrotaHub.Application.DTOs.ViagemDto;
public class ViagemMotoristaResponse
{
    public int Id { get; set; }
    public int VeiculoId { get; set; }
    public string VeiculoModelo { get; set; }
    public string CidadeDestino { get; set; } = string.Empty;
    public double PesoCargaKg { get; set; }
    public double CapacidadeCargaVeiculo { get; set; }
    public DateTime DataViagem { get; set; }
    public decimal ValorAdiantamento { get; set; }
}
