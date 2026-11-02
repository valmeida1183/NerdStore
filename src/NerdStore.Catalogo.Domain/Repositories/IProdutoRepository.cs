using NerdStore.Core.Data;

namespace NerdStore.Catalogo.Domain.Repositories;

public interface IProdutoRepository : IRepository<Produto>
{
    Task<IEnumerable<Produto>> ObterTodos();
    Task<Produto?> ObterPorId(Guid id);
    Task<IEnumerable<Produto>> ObterPorCategoria(Guid categoriaId);
    Task<IEnumerable<Categoria>> ObterCategorias();

    void Adicionar(Produto produto);
    void Adicionar(Categoria categoria);
    void Atualizar(Produto produto);
    void Atualizar(Categoria categoria);
}
