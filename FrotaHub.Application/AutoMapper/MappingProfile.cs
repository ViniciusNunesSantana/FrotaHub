using AutoMapper;
using FrotaHub.Application.DTOs.AdminDto;
using FrotaHub.Application.DTOs.MotoristaDto;
using FrotaHub.Application.DTOs.VeiculoDto;
using FrotaHub.Application.DTOs.ViagemDto;
using FrotaHub.Domain.Models;

namespace FrotaHub.Application.AutoMapper;
public class MappingProfile : Profile
{
    public MappingProfile()
    {

        CreateMap<Admin, AdminRequest>().ReverseMap();
        CreateMap<Admin, AdminResponse>();

        CreateMap<Veiculo, VeiculoRequest>().ReverseMap();
        CreateMap<Veiculo, VeiculoResponse>();
        CreateMap<Veiculo, VeiculoComViagensResponse>();

        CreateMap<Motorista,  MotoristaRequest>().ReverseMap();
        CreateMap<Motorista,  MotoristaResponse>();
        CreateMap<Motorista, MotoristaComViagensResponse>();
        CreateMap<Motorista, MotoristaHistorico>()
            .ForMember(dest => dest.QuantidadeViagens, opt => opt.MapFrom(src => src.Viagens.Count));
        
        CreateMap<Viagem, ViagemMotoristaResponse>()
            .ForMember(dest => dest.VeiculoModelo, opt => opt.MapFrom(src => src.Veiculo.Modelo))
            .ForMember(dest => dest.CapacidadeCargaVeiculo, opt => opt.MapFrom(src => src.Veiculo.CapacidadeCargaKg));

        CreateMap<Viagem, ViagemVeiculoResponse>()
            .ForMember(dest => dest.NomeMotorista, opt => opt.MapFrom(src => src.Motorista.Nome))
            .ForMember(dest => dest.CapacidadeCargaVeiculo, opt => opt.MapFrom(src => src.Veiculo.CapacidadeCargaKg));

        CreateMap<Viagem, ViagemRequest>().ReverseMap();
        CreateMap<Viagem, ViagemResponse>()
            .ForMember(dest => dest.ModeloVeiculo, opt => opt.MapFrom(src => src.Veiculo.Modelo))
            .ForMember(dest => dest.NomeMotorista, opt => opt.MapFrom(src => src.Motorista.Nome))
            .ForMember(dest => dest.CapacidadeCargaVeiculo, opt => opt.MapFrom(src => src.Veiculo.CapacidadeCargaKg));
        
    }
}
