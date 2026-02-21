using System.Collections.Concurrent;
using System.Reflection;
using Finance.Common.Application.Messaging;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Common.Infrastructure.Outbox;

public static class DomainEventHandlersFactory
{
    private static readonly ConcurrentDictionary<string, Type[]> HandlersDictionary = new();

    public static IEnumerable<IDomainEventHandler> GetHandlers(
        Type type,
        IServiceProvider serviceProvider,
        Assembly assembly)
    {
        Type[] domainEventHandlerTypes = HandlersDictionary.GetOrAdd(
            $"{assembly.GetName().Name}{type.Name}",
            _ =>
            {
                Type[] handlerTypes = assembly.GetTypes()
                    .Where(t => t.IsAssignableTo(typeof(IDomainEventHandler<>).MakeGenericType(type)))
                    .ToArray();
                return handlerTypes;
            });

        List<IDomainEventHandler> handlers = [];
        foreach (Type handlerType in domainEventHandlerTypes)
        {
            object? handler = serviceProvider.GetService(handlerType);
            if (handler is IDomainEventHandler domainEventHandler)
            {
                handlers.Add(domainEventHandler);
            }
        }

        return handlers;
    }
}
