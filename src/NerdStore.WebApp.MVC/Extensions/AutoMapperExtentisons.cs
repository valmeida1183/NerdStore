using NerdStore.Catalogo.Application.Services;
namespace NerdStore.WebApp.MVC.Extensions;

public static class AutoMapperExtentisons
{
    public static WebApplicationBuilder ConfigureAutoMapper(this WebApplicationBuilder builder)
    {
        builder.Services.AddAutoMapper(cfg =>
        {
           
        }, typeof(ProdutoAppService).Assembly);

        return builder;
    }
}
