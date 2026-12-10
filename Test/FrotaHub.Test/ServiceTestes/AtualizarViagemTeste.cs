using FrotaHub.Application.DTOs.MotoristaDto;
using FrotaHub.Application.DTOs.VeiculoDto;
using FrotaHub.Application.DTOs.ViagemDto;
using FrotaHub.Domain.Models;
using FrotaHub.Domain.Models.Enums;
using Moq;

namespace FrotaHub.Test.ServiceTestes;
public class AtualizarViagemTeste : ViagemServiceTesteBase
{
    [Fact]
    public async Task AtualizarViagem_ComDadosValidos_DeveAtualizar()
    {

        int idViagem = 1;


        ViagemRequest request = new ViagemRequest
        {
            MotoristaId = 1,
            VeiculoId = 1,
            CidadeDestino = "Rio-Branco",
            DataViagem = DateTime.Now.AddDays(3),
            PesoCargaKg = 80000,
            ValorAdiantamento = 450
        };

        Viagem viagemAntigoSalvaNoBanco = new Viagem(1, 1, "Barueri", 50000, DateTime.Now.AddDays(1), 200);

        _repositorio.Setup(r => r.BuscarAsync(idViagem))
            .ReturnsAsync(viagemAntigoSalvaNoBanco);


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
                CapacidadeCargaKg = 95000
            });

        ViagemResponse responseEsperado = new ViagemResponse { CidadeDestino = "Rio-Branco" };

        _mapper.Setup(m => m.Map<ViagemResponse>(It.IsAny<Viagem>()))
            .Returns(responseEsperado);

        await _service.AtualizarViagem(idViagem, request);

        Assert.Equal("Rio-Branco", request.CidadeDestino);

        _repositorio.Verify(r => r.AtualizarAsync(It.IsAny<Viagem>()), Times.Once);
    }

    [Fact]
    public async Task AtualizarViagem_ViagemNaoExiste_DeveLancarExcecao()
    {
        int idViagem = 99;

        ViagemRequest request = new ViagemRequest
        {
            MotoristaId = 1,
            VeiculoId = 1,
            CidadeDestino = "Mato-Grosso",
            DataViagem = DateTime.Now.AddDays(3),
            PesoCargaKg = 24000,
            ValorAdiantamento = 320
        };

        Viagem viagemAntigaSalva = new Viagem(1, 1, "Belo-Horizonte", 10000, DateTime.Now.AddDays(1), 320);

           _repositorio.Setup(r => r.BuscarAsync(idViagem))
            .ReturnsAsync((Viagem?)null);


        KeyNotFoundException erroCapturado = await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                 _service.AtualizarViagem(idViagem, request));

        Assert.Equal("Viagem nao encontrada", erroCapturado.Message);

        _repositorio.Verify(r => r.AtualizarAsync(It.IsAny<Viagem>()), Times.Never);

    }

    [Fact]
    public async Task AtualizarViagem_NovoPesoAcimaDaCapacidade_DeveLancarExcecao()
    {

        int idViagem = 1;

        ViagemRequest request = new ViagemRequest
        {
            MotoristaId = 1,
            VeiculoId = 1,
            CidadeDestino = "Mato-Grosso",
            DataViagem = DateTime.Now.AddDays(3),
            PesoCargaKg = 24000,
            ValorAdiantamento = 320
        };

        Viagem viagemAntigaSalva = new Viagem(1, 1, "Belo-Horizonte", 20000, DateTime.Now.AddDays(1), 320);

        _repositorio.Setup(r => r.BuscarAsync(idViagem))
            .ReturnsAsync(viagemAntigaSalva);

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
                CapacidadeCargaKg = 20000
            });


        ArgumentOutOfRangeException erroCapturado = await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
               _service.AtualizarViagem(idViagem, request));

        Assert.Equal("O peso da carga e maior que a capacidade de carga do caminhão", erroCapturado.ParamName);

        _repositorio.Verify(r => r.AtualizarAsync(It.IsAny<Viagem>()), Times.Never);
    }

    [Fact]
    public async Task AtualizarViagem_VeiculoIndisponivel_DeveLancarExcecao()
    {
        int idViagem = 1;

        ViagemRequest request = new ViagemRequest
        {
            MotoristaId = 1,
            VeiculoId = 1,
            CidadeDestino = "Mato-Grosso-sul",
            DataViagem = DateTime.Now.AddDays(3),
            PesoCargaKg = 24300,
            ValorAdiantamento = 776
        };

        Viagem viagemAntigaSalva = new Viagem(1, 1, "Parana", 21000, DateTime.Now.AddDays(1), 320);

        _repositorio.Setup(r => r.BuscarAsync(idViagem))
            .ReturnsAsync(viagemAntigaSalva);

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
                StatusVeiculos = StatusVeiculo.EmViagem,
                CapacidadeCargaKg = 35000
            });

        InvalidOperationException erroCapturado = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.AtualizarViagem(idViagem, request));

        Assert.Equal("Veiculo indisponivel no momento", erroCapturado.Message);

        _repositorio.Verify(r => r.AtualizarAsync(It.IsAny<Viagem>()), Times.Never);
    }

    [Fact]
    public async Task AtualizarViagem_MotoristaInativo_DeveLancarExcecao()
    {
        int idViagem = 1;

        ViagemRequest request = new ViagemRequest
        {
            MotoristaId = 1,
            VeiculoId = 1,
            CidadeDestino = "Mato-Grosso",
            DataViagem = DateTime.Now.AddDays(3),
            PesoCargaKg = 90000,
            ValorAdiantamento = 220
        };

        Viagem viagemAntigaSalva = new Viagem(1, 1, "Goias", 12000, DateTime.Now.AddDays(1), 460);

        _repositorio.Setup(r => r.BuscarAsync(idViagem))
            .ReturnsAsync(viagemAntigaSalva);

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
                CapacidadeCargaKg = 30000
            });

        InvalidOperationException erroCapturado = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.AtualizarViagem(idViagem, request));

        Assert.Equal("Motorista indisponivel no momento", erroCapturado.Message);

        _repositorio.Verify(r => r.AtualizarAsync(It.IsAny<Viagem>()), Times.Never);
    }

    [Fact]
    public async Task AtualizarViagem_DataNoPassado_DeveLancarExcecao()
    {
        int idViagem = 1;

        ViagemRequest request = new ViagemRequest
        {
            MotoristaId = 1,
            VeiculoId = 1,
            CidadeDestino = "Manaus",
            DataViagem = DateTime.Now.AddDays(-1),
            PesoCargaKg = 120000,
            ValorAdiantamento = 430
        };

        Viagem viagemAntigaSalva = new Viagem(1, 1, "Bahia", 80000, DateTime.Now.AddDays(1), 320);

        _repositorio.Setup(r => r.BuscarAsync(idViagem))
            .ReturnsAsync(viagemAntigaSalva);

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
                CapacidadeCargaKg = 200000
            });

        ArgumentException erroCapturado = await Assert.ThrowsAsync<ArgumentException>(() =>
                _service.AtualizarViagem(idViagem, request));

        Assert.Equal("Data invalida. Nao pode ser no passado", erroCapturado.Message);

        _repositorio.Verify(r => r.AtualizarAsync(It.IsAny<Viagem>()), Times.Never);
    }

    [Fact]
    public async Task AtualizarViagem_VeiculoNaoExiste_DeveLancarExcecao()
    {
        int idViagem = 1;

        ViagemRequest request = new ViagemRequest
        {
            MotoristaId = 1,
            VeiculoId = 1,
            CidadeDestino = "Amapa",
            DataViagem = DateTime.Now.AddDays(3),
            PesoCargaKg = 20000,
            ValorAdiantamento = 430
        };

        Viagem viagemAntigaSalva = new Viagem(1, 1, "Bahia", 10000, DateTime.Now.AddDays(1), 320);

        _repositorio.Setup(r => r.BuscarAsync(idViagem))
            .ReturnsAsync(viagemAntigaSalva);


        _motorista.Setup(m => m.BuscarMotorista(1))
            .ReturnsAsync(new MotoristaResponse
            {
                Id = 1,
                StatusMotorista = StatusMotorista.Ativo
            });

        _veiculo.Setup(v => v.BuscarVeiculo(1))
            .ReturnsAsync((VeiculoResponse?)null);


        KeyNotFoundException erroCapturado = await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                _service.AtualizarViagem(idViagem, request));

        Assert.Equal("Veiculo nao existe", erroCapturado.Message);

        _repositorio.Verify(r => r.AtualizarAsync(It.IsAny<Viagem>()), Times.Never);
    }


    [Fact]
    public async Task AtualizarViagem_MotoristaNaoExiste_DeveLancarExcecao()
    {
        int idViagem = 1;

        ViagemRequest request = new ViagemRequest
        {
            MotoristaId = 1,
            VeiculoId = 1,
            CidadeDestino = "Santa Catarina",
            DataViagem = DateTime.Now.AddDays(6),
            PesoCargaKg = 10000,
            ValorAdiantamento = 200
        };

        Viagem viagemAntigaSalva = new Viagem(1, 1, "Pernanbuco", 10000, DateTime.Now.AddDays(1), 110);

        _repositorio.Setup(r => r.BuscarAsync(idViagem))
            .ReturnsAsync(viagemAntigaSalva);

        _motorista.Setup(m => m.BuscarMotorista(1))
            .ReturnsAsync((MotoristaResponse?)null);

        _veiculo.Setup(v => v.BuscarVeiculo(1))
            .ReturnsAsync(new VeiculoResponse
            {
                Id = 1,
                StatusVeiculos = StatusVeiculo.Disponivel,
                CapacidadeCargaKg = 50000
            });


        KeyNotFoundException erroCapturado = await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                _service.AtualizarViagem(idViagem, request));

        Assert.Equal("Motorista nao existe", erroCapturado.Message);

        _repositorio.Verify(r => r.AtualizarAsync(It.IsAny<Viagem>()), Times.Never);
    }
}
