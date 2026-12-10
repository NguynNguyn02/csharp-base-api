using MassTransit;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Event = BaseApi.Core.Messaging.Event;

namespace BaseApi.Infrastructure;

public class EventConsumer : IConsumer<Event>
{
    private readonly ILogger<EventConsumer> _logger;

    public EventConsumer(ILogger<EventConsumer> logger)
    {
        _logger = logger;
    }

    public Task Consume(ConsumeContext<Event> context)
    {

        _logger.LogInformation("EventConsumer:" + JsonConvert.SerializeObject(context.Message));
        return Task.CompletedTask;
    }
}
