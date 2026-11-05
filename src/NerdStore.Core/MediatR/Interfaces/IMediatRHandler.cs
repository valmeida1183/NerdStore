using NerdStore.Core.Events;

namespace NerdStore.Core.MediatR.Interfaces;

public interface IMediatRHandler
{
    Task PublicarEvento<T>(T evento) where T : Event;
}
