using BaseApi.Core.Messaging;

namespace BaseApi.Core.Events;

public interface IEventStore
{
    void Save<T>(T theEvent) where T : Event;
}
