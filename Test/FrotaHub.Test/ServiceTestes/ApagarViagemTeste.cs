using FrotaHub.Domain.Models;
using Moq;

namespace FrotaHub.Test.ServiceTestes;
public class ApagarViagemTeste : ViagemServiceTesteBase
{

    [Fact]
    public async Task ApagarViagem_ComDadosValidos_DeveApagar()
    {
        int idViagem = 1;

        Viagem viagemSalva = new Viagem(1, 1, "Fortaleza", 35000, DateTime.Now.AddDays(3), 345);

        _repositorio.Setup(v => v.BuscarAsync(idViagem))
            .ReturnsAsync(viagemSalva);

        await _service.ApagarViagem(idViagem);

        _repositorio.Verify(r => r.ApagarAsync(It.IsAny<Viagem>()), Times.Once);

    }


    [Fact]
    public async Task ApagarViagem_NaoEncontrada_DeveLancarExcecao()
    {
        int idViagem = 99;

        _repositorio.Setup(r => r.BuscarAsync(idViagem))
            .ReturnsAsync((Viagem?)null);

        KeyNotFoundException erroCapturado = await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                _service.ApagarViagem(idViagem));

        Assert.Equal("Viagem nao encontrada", erroCapturado.Message);

        _repositorio.Verify(r => r.ApagarAsync(It.IsAny<Viagem>()), Times.Never);
    }
}
