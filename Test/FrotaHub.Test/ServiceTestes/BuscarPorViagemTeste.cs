using FrotaHub.Application.DTOs.ViagemDto;
using FrotaHub.Domain.Models;
using Moq;

namespace FrotaHub.Test.ServiceTestes;
public class BuscarPorViagemTeste : ViagemServiceTesteBase
{

    [Fact]
    public async Task BuscarViagem_ComDadosValidos_DeveAcharViagem()
    {
        int idViagem = 1;

        Viagem viagemSalva = new Viagem(1, 1, "Sergipe", 35000, DateTime.Now.AddDays(3), 345);

        _viagem.Setup(v => v.BuscarViagemComMotoristaEVeiculo(idViagem))
            .ReturnsAsync(viagemSalva);

        ViagemResponse respostaEsperada = new ViagemResponse { CidadeDestino = "Sergipe" };
        _mapper.Setup(m => m.Map<ViagemResponse>(viagemSalva))
            .Returns(respostaEsperada);

        ViagemResponse? resultado =  await _service.BuscarViagem(idViagem);

        Assert.Same(respostaEsperada, resultado);
    }


    [Fact]
    public async Task BuscarViagem_NaoEcontrada_DeveLancarExecao()
    {
        int idViagem = 99;

        _viagem.Setup(r => r.BuscarViagemComMotoristaEVeiculo(idViagem))
            .ReturnsAsync((Viagem?)null);

        KeyNotFoundException erroCapturado = await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                _service.BuscarViagem(idViagem));

        Assert.Equal("Viagem nao encontrada", erroCapturado.Message);

        _viagem.Verify(r => r.BuscarAsync(It.IsAny<int>()), Times.Never);
    }


    [Fact]
    public async Task BuscarViagem_IdVemZero_DeveLancarExecao()
    {
        int idViagem = 0;

        _repositorio.Setup(r => r.BuscarAsync(idViagem))
            .ReturnsAsync((Viagem?)null);

        ArgumentOutOfRangeException erroCapturado = await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
                _service.BuscarViagem(idViagem));

        Assert.Equal("Viagem nao encontrada", erroCapturado.ParamName);

    }
}
