using NerdStore.WebApp.MVC.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();


// Calling the extension methods to configure services
builder.ConfigureDataContext();
builder.ConfigureIdentity();
builder.ConfigureCookiePolicy();
builder.ConfigureAutoMapper();
builder.ConfigureMediatR();
builder.ConfigureDependencyInjection();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
} else
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseCookiePolicy();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

// Razor Pages do ASP.NET Core Identity (Login, Register, Manage, Logout)
app.MapRazorPages();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Vitrine}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
