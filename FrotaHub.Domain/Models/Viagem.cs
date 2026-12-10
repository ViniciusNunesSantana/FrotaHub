namespace FrotaHub.Domain.Models;
public class Viagem
{
    public int Id { get; private set; }
    public int VeiculoId { get; private set; }
    public Veiculo Veiculo { get; private set; }
    public int MotoristaId { get; private set; }
    public Motorista Motorista { get; private set; }
    public string CidadeDestino { get; private set; } = string.Empty;
    public double PesoCargaKg { get; private set; }
    public DateTime DataViagem { get; private set; }
    public decimal ValorAdiantamento { get; private set; }

    public Viagem(int veiculoId, int motoristaId, string cidadeDestino, double pesoCargaKg, DateTime dataViagem, decimal valorAdiantamento)
    {

        if (string.IsNullOrWhiteSpace(cidadeDestino))
            throw new ArgumentException("Destino invalido", nameof(cidadeDestino));

        if (pesoCargaKg <= 0)
            throw new ArgumentOutOfRangeException(nameof(pesoCargaKg), "Carga nao pode ter peso 0 ou menor");

        if (dataViagem == default)
            throw new ArgumentException("Data viagem deve ser informada", nameof(dataViagem));

        if (valorAdiantamento <= 0)
            throw new ArgumentOutOfRangeException(nameof(valorAdiantamento), "Valor de adiantamento nao pode ser 0 ou menor");

        VeiculoId = veiculoId;
        MotoristaId = motoristaId;
        CidadeDestino = cidadeDestino;
        PesoCargaKg = pesoCargaKg;
        DataViagem = dataViagem;
        ValorAdiantamento = valorAdiantamento;
    }

    public void AtualizarViagem(int veiculoId, int motoristaId, string cidadeDestino, double pesoCargaKg, DateTime dataViagem, decimal valorAdiantamento)
    {
        if (string.IsNullOrWhiteSpace(cidadeDestino))
            throw new ArgumentException("Destino invalido", nameof(cidadeDestino));

        if (pesoCargaKg <= 0)
            throw new ArgumentOutOfRangeException(nameof(pesoCargaKg), "Carga nao pode ter peso 0 ou menor");

        if (dataViagem == default)
            throw new ArgumentException("Data viagem deve ser informada", nameof(dataViagem));

        if (valorAdiantamento <= 0)
            throw new ArgumentOutOfRangeException(nameof(valorAdiantamento), "Valor de adiantamento nao pode ser 0 ou menor");

        VeiculoId = veiculoId;
        MotoristaId = motoristaId;
        CidadeDestino = cidadeDestino;
        PesoCargaKg = pesoCargaKg;
        DataViagem = dataViagem;
        ValorAdiantamento = valorAdiantamento;
    }


}
