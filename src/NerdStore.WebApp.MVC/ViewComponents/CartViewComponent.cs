using Microsoft.AspNetCore.Mvc;

namespace NerdStore.WebApp.MVC.ViewComponents;

/// <summary>
/// View component do carrinho de compras (ícone exibido na navbar).
/// </summary>
public class CartViewComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }
}
