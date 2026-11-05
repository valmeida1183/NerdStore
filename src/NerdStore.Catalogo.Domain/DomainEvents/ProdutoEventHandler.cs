using MediatR;
using NerdStore.Catalogo.Domain.Repositories;

namespace NerdStore.Catalogo.Domain.DomainEvents;

public class ProdutoEventHandler : INotificationHandler<ProdutoAbaixoEstoqueEvent>
{
    private readonly IProdutoRepository _produtoRepository;

    public ProdutoEventHandler(IProdutoRepository produtoRepository)
    {
        _produtoRepository = produtoRepository;
    }   

    public async Task Handle(ProdutoAbaixoEstoqueEvent notification, CancellationToken cancellationToken)
    {
        var produto = await _produtoRepository.ObterPorId(notification.AggregateId);

        // Enviar um email para administração do estoque informando que o produto está com estoque baixo
    }
}
