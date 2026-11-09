using AutoMapper;
using NerdStore.Catalogo.Application.DTOs;
using NerdStore.Catalogo.Domain;
using NerdStore.Catalogo.Domain.DomainServices;
using NerdStore.Catalogo.Domain.Repositories;
using NerdStore.Core.DomainObjects.Exceptions;

namespace NerdStore.Catalogo.Application.Services;

public class ProdutoAppService : IProdutoAppService
{
    private readonly IProdutoRepository _produtoRepository;
    private readonly IEstoqueService _estoqueService;
    private readonly IMapper _mapper;

    public ProdutoAppService(IProdutoRepository produtoRepository, IEstoqueService estoqueService, IMapper mapper)
    {
        _produtoRepository = produtoRepository;
        _estoqueService = estoqueService;
        _mapper = mapper;
    }

    public async Task AdicionarProduto(ProdutoDTO produtoDTO)
    {
        var produto = _mapper.Map<Produto>(produtoDTO);
        _produtoRepository.Adicionar(produto);

        await _produtoRepository.UnitOfWork.Commit();

    }

    public async Task AtualizarProduto(ProdutoDTO produtoDTO)
    {
        var produto = _mapper.Map<Produto>(produtoDTO);
        _produtoRepository.Atualizar(produto);

        await _produtoRepository.UnitOfWork.Commit();
    }

    public async Task<ProdutoDTO> DebitarEstoque(Guid id, int quantidade)
    {
        var debitado = await _estoqueService.DebitarEstoque(id, quantidade);
        if (!debitado)
        {
            throw new DomainException("Falha ao debitar estoque");
        }

        return _mapper.Map<ProdutoDTO>(await _produtoRepository.ObterPorId(id));
    }

    public async Task<IEnumerable<CategoriaDTO>> ObterCategorias()
    {
        return _mapper.Map<IEnumerable<CategoriaDTO>>(await _produtoRepository.ObterCategorias());
    }

    public async Task<IEnumerable<ProdutoDTO>> ObterPorCategoria(int codigo)
    {
        return _mapper.Map<IEnumerable<ProdutoDTO>>(await _produtoRepository.ObterPorCategoria(codigo));
    }

    public async Task<ProdutoDTO> ObterPorId(Guid id)
    {
       return _mapper.Map<ProdutoDTO>(await _produtoRepository.ObterPorId(id));
    }

    public async Task<IEnumerable<ProdutoDTO>> ObterTodos()
    {
        return _mapper.Map<IEnumerable<ProdutoDTO>>(await _produtoRepository.ObterTodos());
    }

    public async Task<ProdutoDTO> ReporEstoque(Guid id, int quantidade)
    {
        if (!await _estoqueService.ReporEstoque(id, quantidade))
        {
            throw new DomainException("Falha ao repor estoque");
        }

        return _mapper.Map<ProdutoDTO>(await _produtoRepository.ObterPorId(id));
    }

    public void Dispose()
    {
        _produtoRepository?.Dispose();
        _estoqueService?.Dispose();
    }
}
