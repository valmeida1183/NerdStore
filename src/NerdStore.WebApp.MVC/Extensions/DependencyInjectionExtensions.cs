using MediatR;
using NerdStore.Catalogo.Application.Services;
using NerdStore.Catalogo.Data.Repositories;
using NerdStore.Catalogo.Domain.DomainEvents;
using NerdStore.Catalogo.Domain.DomainServices;
using NerdStore.Catalogo.Domain.Repositories;
using NerdStore.Core.Communication.Mediator;
using NerdStore.Core.Messages.CommonMessages.Notifications;
using NerdStore.Vendas.Application.Commands;
using NerdStore.Vendas.Application.Events;
using NerdStore.Vendas.Application.Queries;
using NerdStore.Vendas.Data.Repository;
using NerdStore.Vendas.Domain.Repositories;

namespace NerdStore.WebApp.MVC.Extensions;

public static class DependencyInjectionExtensions
{
    public static WebApplicationBuilder ConfigureDependencyInjection(this WebApplicationBuilder builder)
    {
        // Mediator
        builder.Services.AddScoped<IMediatorHandler, MediatorHandler>();

        // Notifications
        builder.Services.AddScoped<INotificationHandler<DomainNotification>, DomainNotificationHandler>();

        // Catalogo
        builder.Services.AddScoped<IProdutoAppService, ProdutoAppService>();
        builder.Services.AddScoped<IEstoqueService, EstoqueService>();
        builder.Services.AddScoped<IProdutoRepository, ProdutoRepository>();

        builder.Services.AddScoped<INotificationHandler<ProdutoAbaixoEstoqueEvent>, ProdutoEventHandler>();

        // Vendas
        builder.Services.AddScoped<IRequestHandler<AdicionarItemPedidoCommand, bool>, PedidoCommandHandler>();
        builder.Services.AddScoped<IPedidoRepository, PedidoRepository>();
        builder.Services.AddScoped<IPedidoQueries, PedidoQueries>();

        builder.Services.AddScoped<INotificationHandler<PedidoRascunhoIniciadoEvent>, PedidoEventHandler>();
        builder.Services.AddScoped<INotificationHandler<PedidoAtualizadoEvent>, PedidoEventHandler>();
        builder.Services.AddScoped<INotificationHandler<PedidoItemAdicionadoEvent>, PedidoEventHandler>();

        return builder;
    }
}
