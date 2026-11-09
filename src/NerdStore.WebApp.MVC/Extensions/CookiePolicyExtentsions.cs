namespace NerdStore.WebApp.MVC.Extensions;

public static class CookiePolicyExtentsions
{
    public static WebApplicationBuilder ConfigureCookiePolicy(this WebApplicationBuilder builder)
    {
        builder.Services.Configure<CookiePolicyOptions>(options =>
        {
            options.CheckConsentNeeded = context => true;
            options.MinimumSameSitePolicy = SameSiteMode.None;
        });

        return builder;
    }
}
