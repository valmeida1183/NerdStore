using AutoMapper;
using NerdStore.Catalogo.Application.DTOs;
using NerdStore.Catalogo.Domain;

namespace NerdStore.Catalogo.Application.AutoMapper;

internal class DomainToDTOMappingProfile : Profile
{
    public DomainToDTOMappingProfile()
    {
        CreateMap<Categoria, CategoriaDTO>();
        CreateMap<Produto, ProdutoDTO>()    
            .ForMember(dest => dest.Largura, opt => opt.MapFrom(src => src.Dimensoes.Largura))
            .ForMember(dest => dest.Altura, opt => opt.MapFrom(src => src.Dimensoes.Altura))
            .ForMember(dest => dest.Profundidade, opt => opt.MapFrom(src => src.Dimensoes.Profundidade));
    }
}
