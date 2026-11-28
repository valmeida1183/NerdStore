using MediatR;
using Microsoft.AspNetCore.Mvc;
using NerdStore.Core.Messages.CommonMessages.Notifications;

namespace NerdStore.WebApp.MVC.ViewComponents;

public class SummaryViewComponent : ViewComponent
{
    private readonly DomainNotificationHandler _domainNotificationHandler;

    public SummaryViewComponent(INotificationHandler<DomainNotification> domainNotificationHandler)
    {
        _domainNotificationHandler = (DomainNotificationHandler)domainNotificationHandler;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var notificacoes = await Task.FromResult(_domainNotificationHandler.ObterNotificacoes());
        notificacoes.ForEach(c => ViewData.ModelState.AddModelError(string.Empty, c.Value));

        return View();
    }
}
