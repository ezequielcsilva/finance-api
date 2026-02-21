using System.Collections.Concurrent;
using System.Reflection;
using Finance.Common.Application.EventBus;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Common.Infrastructure.Inbox;

public static class IntegrationEventHandlersFactory
{
    private static readonly ConcurrentDictionary<string, Type[]> HandlersDictionary = new();

    public static IEnumerable<IIntegrationEventHandler> GetHandlers(
        Type type,
        IServiceProvider serviceProvider,
        Assembly assembly)
    {
        Type[] handlerTypes = HandlersDictionary.GetOrAdd(
            $"{assembly.GetName().Name}{type.Name}",
            _ =>
            {
                Type[] types = assembly.GetTypes()
                    .Where(t => t.IsAssignableTo(typeof(IIntegrationEventHandler<>).MakeGenericType(type)))
                    .ToArray();
                return types;
            });

        List<IIntegrationEventHandler> handlers = [];
        foreach (Type handlerType in handlerTypes)
        {
            object? handler = serviceProvider.GetService(handlerType);
            if (handler is IIntegrationEventHandler integrationEventHandler)
            {
                handlers.Add(integrationEventHandler);
            }
        }

        return handlers;
    }
}
