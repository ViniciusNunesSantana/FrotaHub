using FrotaHub.Domain.Models;

namespace FrotaHub.Test.EntidadesTestes;
public class ViagemTestes
{
    [Fact]
    public void Construtor_ComDadosValidos_DeveCriarViagem()
    {
        // Arrange(preparar): monta os dados

        int veiculoId = 1;
        int motoristaId = 1;

        // Act(agir): executa o que está sendo testado

        Viagem viagem = new Viagem(veiculoId, motoristaId, "Sao-Paulo", 15000, new DateTime(2026, 10, 30), 1270.45m);

        // Assert (conferir): verifica o resultado

        Assert.Equal(veiculoId, viagem.VeiculoId);
        Assert.Equal(motoristaId, viagem.MotoristaId);
        Assert.Equal("Sao-Paulo", viagem.CidadeDestino);
        Assert.Equal(15000, viagem.PesoCargaKg);
        Assert.Equal(new DateTime(2026, 10, 30), viagem.DataViagem);
        Assert.Equal(1270.45m, viagem.ValorAdiantamento);

    }

    [Fact]
    public void Construtor_PesoCargaZero_DeveLancarExcecao()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
              new Viagem(1, 1, "Minas Gerais", 0, new DateTime(2026, 10, 30), 1270.45m));
    }

    [Fact]
    public void Construtor_ValorAdiantamentoZero_DeveLancarExcecao()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
              new Viagem(1, 1, "Minas Gerais", 15000, new DateTime(2026, 10, 30), 0));
    }

    [Fact]
    public void Construtor_DataViagem_DeveLancarExcecao()
    {
        Assert.Throws<ArgumentException>(() =>
              new Viagem(1, 1, "Minas Gerais", 15000, default(DateTime), 340));
    }

    [Fact]
    public void AtualizarViagem_ComDadosValidos_DeveAtualizarViagem()
    {
        // Arrange(preparar): monta os dados
        Viagem viagem = new Viagem(1, 1, "Sao-Paulo", 15000, new DateTime(2026, 10, 30), 1270.45m);

        // Act(agir): executa o que está sendo testado
        viagem.AtualizarViagem(2, 4, "Coritiba", 23000, new DateTime(2026, 11, 15), 2730.56m);

        // Assert (conferir): verifica o resultado

        Assert.Equal(2, viagem.VeiculoId);
        Assert.Equal(4, viagem.MotoristaId);
        Assert.Equal("Coritiba", viagem.CidadeDestino);
        Assert.Equal(23000, viagem.PesoCargaKg);
        Assert.Equal(new DateTime(2026, 11, 15), viagem.DataViagem);
        Assert.Equal(2730.56m, viagem.ValorAdiantamento);

    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Construtor_ComCidadeVazia_DeveLancarExcecao(string? cidade)
    {
        Assert.Throws<ArgumentException>(() =>
             new Viagem(1, 1, cidade!, 15000, new DateTime(2026, 10, 30), 1270.45m));
    }


    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    public void AtualizarViagem_ValorAdiantamentoZeroOuAbaixo_DeveLancarExcecao(decimal valor)
    {
        Viagem viagem = new Viagem(1, 1, "Sao-Paulo", 15000, new DateTime(2026, 10, 30), 1270.45m);

        Assert.Throws<ArgumentOutOfRangeException>(() =>
        viagem.AtualizarViagem(1, 1, "Minas-Gerais", 10000, new DateTime(2026, 10, 30), valor));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    public void AtualizarViagem_PesoCargaZeroOuAbaixo_DeveLancarExcecao(int valor)
    {
        Viagem viagem = new Viagem(1, 1, "Sao-Paulo", 15000, new DateTime(2026, 10, 30), 1270.45m);

        Assert.Throws<ArgumentOutOfRangeException>(() =>
        viagem.AtualizarViagem(1, 1, "Minas-Gerais", valor, new DateTime(2026, 10, 30), 1270.45m));
    }
}
