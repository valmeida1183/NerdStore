using AutoMapper;
using NerdStore.Catalogo.Application.DTOs;
using NerdStore.Catalogo.Domain;
using NerdStore.Catalogo.Domain.ValueObjects;

namespace NerdStore.Catalogo.Application.AutoMapper;

internal class DTOToDomainMappingProfile : Profile
{
    public DTOToDomainMappingProfile()
    {
        CreateMap<CategoriaDTO, Categoria>()
            .ConstructUsing(ctor => new Categoria(ctor.Nome, ctor.Codigo));

        CreateMap<ProdutoDTO, Produto>()
            .ConstructUsing(p => 
                new Produto(p.Nome, p.Descricao, p.Ativo, 
                p.Valor, p.CategoriaId, p.DataCadastro, 
                p.Imagem, new Dimensoes(p.Altura, p.Largura, p.Profundidade)));
    }
}
