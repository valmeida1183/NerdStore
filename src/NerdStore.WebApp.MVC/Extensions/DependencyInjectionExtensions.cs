using MediatR;
using NerdStore.Catalogo.Application.Services;
using NerdStore.Catalogo.Data.Repositories;
using NerdStore.Catalogo.Domain.DomainEvents;
using NerdStore.Catalogo.Domain.DomainServices;
using NerdStore.Catalogo.Domain.Repositories;
using NerdStore.Core.MediatR;
using NerdStore.Core.MediatR.Interfaces;
using NerdStore.Vendas.Application.Commands;

namespace NerdStore.WebApp.MVC.Extensions;

public static class DependencyInjectionExtensions
{
    public static WebApplicationBuilder ConfigureDependencyInjection(this WebApplicationBuilder builder)
    {
        // Mediator
        builder.Services.AddScoped<IMediatRHandler, MediatRHandler>();

        // Catalogo
        builder.Services.AddScoped<IProdutoAppService, ProdutoAppService>();
        builder.Services.AddScoped<IEstoqueService, EstoqueService>();
        builder.Services.AddScoped<IProdutoRepository, ProdutoRepository>();

        builder.Services.AddScoped<INotificationHandler<ProdutoAbaixoEstoqueEvent>, ProdutoEventHandler>();

        // Vendas
        builder.Services.AddScoped<IRequestHandler<AdicionarItemPedidoCommand, bool>, PedidoCommandHandler>();

        return builder;
    }
}
