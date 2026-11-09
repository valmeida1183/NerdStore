using NerdStore.Catalogo.Application.Services;
using NerdStore.Catalogo.Data.Repositories;
using NerdStore.Catalogo.Domain.DomainServices;
using NerdStore.Catalogo.Domain.Repositories;
using NerdStore.Core.MediatR;
using NerdStore.Core.MediatR.Interfaces;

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


        return builder;
    }
}
