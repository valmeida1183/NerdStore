namespace NerdStore.WebApp.MVC.Extensions;

public static class MediatRExtensions
{
    public static WebApplicationBuilder ConfigureMediatR(this WebApplicationBuilder builder)
    {
        builder.Services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
        });
        return builder;
    }
}
