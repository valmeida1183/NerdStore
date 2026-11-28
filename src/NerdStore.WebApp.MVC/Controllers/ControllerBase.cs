using MediatR;
using Microsoft.AspNetCore.Mvc;
using NerdStore.Core.Communication.Mediator;
using NerdStore.Core.Messages.CommonMessages.Notifications;

namespace NerdStore.WebApp.MVC.Controllers;

public class ControllerBase : Controller
{
    private readonly DomainNotificationHandler _domainNotificationHandler;
    private readonly IMediatorHandler _mediatorHandler;

    protected Guid ClienteId = Guid.Parse("01a2105a-eefb-7002-9efc-39ff1dcb0a48");

    public ControllerBase(INotificationHandler<DomainNotification> domainNotificationHandler, IMediatorHandler mediatorHandler)
    {
        _domainNotificationHandler = (DomainNotificationHandler)domainNotificationHandler;
        _mediatorHandler = mediatorHandler;
    }

    protected bool OperacaoValida()
    {
        return (!_domainNotificationHandler.TemNotificacao());
    }

    protected IEnumerable<string> ObterMensagensErro()
    {
        return _domainNotificationHandler.ObterNotificacoes()
            .Select(c => c.Value)
            .ToList();
    }

    protected void NotificarErro(string codigo, string mensagem)
    {
        _mediatorHandler.PublicarNotificacao(new DomainNotification(codigo, mensagem));
    }
}
