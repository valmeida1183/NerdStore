using Microsoft.EntityFrameworkCore;
using NerdStore.Catalogo.Data;
using NerdStore.Vendas.Data;

namespace NerdStore.WebApp.MVC.Extensions;

public static  class DataContextExtensions
{
    public static WebApplicationBuilder ConfigureDataContext(this WebApplicationBuilder builder)
    {
        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
        builder.Services.AddDbContext<CatalogoContext>(opt => opt.UseSqlServer(connectionString));
        builder.Services.AddDbContext<VendasContext>(opt => opt.UseSqlServer(connectionString));
        
        return builder;
    }
}
