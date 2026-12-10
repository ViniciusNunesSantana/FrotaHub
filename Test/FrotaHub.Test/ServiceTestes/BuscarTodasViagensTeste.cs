using FrotaHub.Domain.Models;
using Moq;

namespace FrotaHub.Test.ServiceTestes;
public class BuscarTodasViagensTeste : ViagemServiceTesteBase
{
    [Theory]
    [InlineData(0, 10, 1, 10)]
    [InlineData(-5, 80, 1, 50)]
    [InlineData(1, 100, 1, 50)]
    [InlineData(1, 0, 1, 1)]
    public async Task BuscarTodasViagens_BuscaValida_DeveRetornaTodos(int page, int pageSize, int pageEsperada, int pageSizeEsperado)
    {
        _viagem.Setup(v => v.BuscarViagens(pageEsperada, pageSizeEsperado))
            .ReturnsAsync(new List<Viagem>());

        await _service.BuscarTodasViagens(page, pageSize);

        _viagem.Verify(v => v.BuscarViagens(pageEsperada, pageSizeEsperado), Times.Once);
    }
}
