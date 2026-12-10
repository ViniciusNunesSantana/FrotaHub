using FrotaHub.Application.DTOs.MotoristaDto;
using FrotaHub.Application.DTOs.VeiculoDto;
using FrotaHub.Application.DTOs.ViagemDto;
using FrotaHub.Domain.Models.Enums;
using FrotaHub.Domain.Models;
using Moq;

namespace FrotaHub.Test.ServiceTestes;
public class AdicionarViagemTeste : ViagemServiceTesteBase
{

    [Fact]
    public async Task AdicionarViagem_ComDadosValidos_DeveAdicionar()
    {
        ViagemRequest request = new ViagemRequest
        {
            VeiculoId = 1,
            MotoristaId = 1,
            CidadeDestino = "Sao-Paulo",
            PesoCargaKg = 10000,
            DataViagem = DateTime.Now.AddDays(5),
            ValorAdiantamento = 500m
        };

        _motorista.Setup(m => m.BuscarMotorista(1))
            .ReturnsAsync(new MotoristaResponse
            {
                Id = 1,
                StatusMotorista = StatusMotorista.Ativo
            });

        _veiculo.Setup(v => v.BuscarVeiculo(1))
            .ReturnsAsync(new VeiculoResponse
            {
                Id = 1,
                CapacidadeCargaKg = 11000,
                StatusVeiculos = StatusVeiculo.Disponivel
            });

        ViagemResponse responseEsperado = new ViagemResponse { CidadeDestino = "Sao-Paulo" };
        _mapper.Setup(m => m.Map<ViagemResponse>(It.IsAny<Viagem>()))
            .Returns(responseEsperado);


        var resultado = await _service.AdicionarViagem(request);

        // act + assert

        Assert.NotNull(resultado);
        Assert.Equal("Sao-Paulo", request.CidadeDestino);

        _repositorio.Verify(r => r.AdicionarAsync(It.IsAny<Viagem>()), Times.Once);
    }



    [Fact]
    public async Task AdicionarViagem_VeiculoIndisponivel_DeveLancarExcecao()
    {
        // Arrage
        ViagemRequest request = new ViagemRequest
        {
            VeiculoId = 1,
            MotoristaId = 1,
            CidadeDestino = "Sao-Paulo",
            PesoCargaKg = 5000,
            DataViagem = DateTime.Now.AddDays(5),
            ValorAdiantamento = 500m
        };

        _motorista.Setup(m => m.BuscarMotorista(1))
            .ReturnsAsync(new MotoristaResponse
            {
                Id = 1,
                StatusMotorista = StatusMotorista.Ativo
            });

        _veiculo.Setup(v => v.BuscarVeiculo(1))
            .ReturnsAsync(new VeiculoResponse
            {
                Id = 1,
                CapacidadeCargaKg = 10000,
                StatusVeiculos = StatusVeiculo.EmManutencao
            });

        // act + assert
        InvalidOperationException erroCapturado = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.AdicionarViagem(request));

        Assert.Equal("Veiculo indisponivel no momento", erroCapturado.Message);

        _repositorio.Verify(r => r.AdicionarAsync(It.IsAny<Viagem>()), Times.Never);

    }


    [Fact]
    public async Task AdicionarViagem_DataNoPassado_DeveLancarExcecao()
    {
        ViagemRequest request = new ViagemRequest
        {
            MotoristaId = 1,
            VeiculoId = 1,
            CidadeDestino = "Rio de janeiro",
            PesoCargaKg = 500,
            ValorAdiantamento = 100,
            DataViagem = DateTime.Now.AddDays(-1)
        };

        _motorista.Setup(m => m.BuscarMotorista(1))
            .ReturnsAsync(new MotoristaResponse
            {
                Id = 1,
                StatusMotorista = StatusMotorista.Ativo
            });

        _veiculo.Setup(v => v.BuscarVeiculo(1))
            .ReturnsAsync(new VeiculoResponse
            {
                Id = 1,
                StatusVeiculos = StatusVeiculo.Disponivel,
                CapacidadeCargaKg = 1000
            });


        ArgumentException erroCapturado = await Assert.ThrowsAsync<ArgumentException>(() =>
                 _service.AdicionarViagem(request));

        Assert.Equal("Data invalida. Nao pode ser no passado", erroCapturado.Message);

        _repositorio.Verify(r => r.AdicionarAsync(It.IsAny<Viagem>()), Times.Never);
    }

    [Fact]
    public async Task AdicionarViagem_MotoristaInativo_DeveLancarExcecao()
    {
        ViagemRequest request = new ViagemRequest
        {

            MotoristaId = 1,
            VeiculoId = 1,
            CidadeDestino = "Coritiba",
            PesoCargaKg = 500,
            ValorAdiantamento = 100,
            DataViagem = DateTime.Now.AddDays(7)
        };

        _motorista.Setup(m => m.BuscarMotorista(1))
            .ReturnsAsync(new MotoristaResponse
            {
                Id = 1,
                StatusMotorista = StatusMotorista.Inativo
            });

        _veiculo.Setup(v => v.BuscarVeiculo(1))
            .ReturnsAsync(new VeiculoResponse
            {
                Id = 1,
                StatusVeiculos = StatusVeiculo.Disponivel,
                CapacidadeCargaKg = 1000
            });

        InvalidOperationException erroCapturado = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                 _service.AdicionarViagem(request));

        Assert.Equal("Motorista indisponivel no momento", erroCapturado.Message);

        _repositorio.Verify(r => r.AdicionarAsync(It.IsAny<Viagem>()), Times.Never);
    }


    [Fact]
    public async Task AdicionarViagem_VeiculoNaoExiste_DeveLancarExcecao()
    {
        // Arrage
        ViagemRequest request = new ViagemRequest
        {
            MotoristaId = 1,
            VeiculoId = 1,
            CidadeDestino = "Sao-Paulo",
            PesoCargaKg = 5000,
            DataViagem = DateTime.Now.AddDays(5),
            ValorAdiantamento = 500m
        };

        _motorista.Setup(m => m.BuscarMotorista(1))
            .ReturnsAsync(new MotoristaResponse
            {
                Id = 1,
                StatusMotorista = StatusMotorista.Ativo
            });

        _veiculo.Setup(v => v.BuscarVeiculo(1))
            .ReturnsAsync((VeiculoResponse?)null);

        // act + assert
        KeyNotFoundException erroCapturado = await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.AdicionarViagem(request));

        Assert.Equal("Veiculo nao existe", erroCapturado.Message);

        _repositorio.Verify(r => r.AdicionarAsync(It.IsAny<Viagem>()), Times.Never);

    }


    [Fact]
    public async Task AdicionarViagem_CargaPesadaDemais_DeveLancarExcecao()
    {
        ViagemRequest request = new ViagemRequest
        {
            MotoristaId = 1,
            VeiculoId = 1,
            CidadeDestino = "Para",
            PesoCargaKg = 150000,
            DataViagem = DateTime.Now.AddDays(3),
            ValorAdiantamento = 750
        };

        _motorista.Setup(m => m.BuscarMotorista(1))
            .ReturnsAsync(new MotoristaResponse
            {
                Id = 1,
                StatusMotorista = StatusMotorista.Ativo
            });

        _veiculo.Setup(v => v.BuscarVeiculo(1))
            .ReturnsAsync(new VeiculoResponse
            {
                Id = 1,
                CapacidadeCargaKg = 100000,
                StatusVeiculos = StatusVeiculo.Disponivel
            });

        ArgumentOutOfRangeException erroCapturado = await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => _service.AdicionarViagem(request));

        Assert.Equal("O peso da carga e maior que a capacidade de carga do caminhão", erroCapturado.ParamName);

        _repositorio.Verify(r => r.AdicionarAsync(It.IsAny<Viagem>()), Times.Never);
    }
}
