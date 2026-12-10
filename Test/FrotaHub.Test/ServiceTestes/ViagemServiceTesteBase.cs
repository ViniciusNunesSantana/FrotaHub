using AutoMapper;
using FrotaHub.Application.Service.InterfaceService;
using FrotaHub.Application.Service.RepositorioService;
using FrotaHub.Domain.Interface;
using FrotaHub.Domain.Models;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace FrotaHub.Test.ServiceTestes;
public abstract class  ViagemServiceTesteBase
{
    protected readonly Mock<Interface<Viagem>> _repositorio = new();
    protected readonly Mock<IMapper> _mapper = new();
    protected readonly Mock<IMotoristaService> _motorista = new();
    protected readonly Mock<IVeiculoService> _veiculo = new();
    protected readonly Mock<IViagemInterface> _viagem = new();
    protected readonly ViagemService _service;

    public ViagemServiceTesteBase()
    {
        _service = new ViagemService(_repositorio.Object, _mapper.Object, _motorista.Object,
                                     _veiculo.Object, _viagem.Object, NullLogger<ViagemService>.Instance);
    }
   
}
