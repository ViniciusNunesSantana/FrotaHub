using FrotaHub.Domain.Models;
using FrotaHub.Domain.Models.Enums;

namespace FrotaHub.Test.EntidadesTestes;
public class VeiculoTestes
{
    [Fact]
    public void Construtor_ComDadosValidos_DeveCriarVeiculo()
    {
        // Arrange(preparar): monta os dados

        string placa = "ABC1D23";

        // Act(agir): executa o que está sendo testado

        Veiculo veiculo = new Veiculo(placa, "Volvo FH", 20000, StatusVeiculo.Disponivel);

        // Assert (conferir): verifica o resultado

        Assert.Equal(placa, veiculo.Placa);
        Assert.Equal("Volvo FH", veiculo.Modelo);
        Assert.Equal(StatusVeiculo.Disponivel, veiculo.StatusVeiculos);
    }

   
    [Fact]
    public void Construtor_CapacidadeZero_DeveLancarExcecao()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
               new Veiculo("ABC1D23", "Volvo FH", 0, StatusVeiculo.Disponivel));
    }

    [Fact]
    public void Construtor_StatusInvalido_DeveLancarExcecao()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
               new Veiculo("ABC1D23", "Volvo FH", 9000, (StatusVeiculo)99));
    }

    [Fact]
    public void AlterarVeiculo_ComDadosValidos_DeveAtualizarVeiculo()
    {

        // Arrange(preparar): monta os dados

        string placa = "ABC1D23";

        // Act(agir): executa o que está sendo testado

        Veiculo veiculo = new Veiculo(placa, "Volvo FH", 20000, StatusVeiculo.Disponivel);

        veiculo.AlterarVeiculo("EFG4H56", "Mercedes", 35000);

        // Assert (conferir): verifica o resultado

        Assert.Equal("EFG4H56", veiculo.Placa);
        Assert.Equal("Mercedes", veiculo.Modelo);
        Assert.Equal(35000, veiculo.CapacidadeCargaKg);
        Assert.Equal(StatusVeiculo.Disponivel, veiculo.StatusVeiculos);
    }

    [Fact]
    public void AlterarStatus_ComDadosValidos_DeveAtualizarStatusVeiculo()
    {
        // Arrange(preparar): monta os dados

        Veiculo veiculo = new Veiculo("ABC1D23", "Volvo FH", 20000, StatusVeiculo.Disponivel);

        // Act(agir): executa o que está sendo testado

        veiculo.AlterarStatus(StatusVeiculo.EmViagem);

        // Assert (conferir): verifica o resultado

        Assert.Equal(StatusVeiculo.EmViagem, veiculo.StatusVeiculos);
    }

    [Fact]
    public void AlterarStatus_ComDadosInvalidos_DeveLancarExcecao()
    {
        // Arrange(preparar): monta os dados

        StatusVeiculo status = (StatusVeiculo)99;

        // Act(agir): executa o que está sendo testado

        Veiculo veiculo = new Veiculo("ABC1D23", "Volvo FH", 20000, StatusVeiculo.Disponivel);

        // Assert (conferir): verifica o resultado

        Assert.Throws<ArgumentOutOfRangeException>(() => veiculo.AlterarStatus(status));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Construtor_ComPlacaInvalida_DeveLancarExcecao(string? placa)
    {
        Assert.Throws<ArgumentException>(() =>
             new Veiculo(placa!, "Volvo FH", 20000, StatusVeiculo.Disponivel));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Construtor_ComModeloInvalida_DeveLancarExcecao(string? modelo)
    {
        Assert.Throws<ArgumentException>(() =>
              new Veiculo("ABC1D23", modelo!, 20000, StatusVeiculo.Disponivel));
    }
}
