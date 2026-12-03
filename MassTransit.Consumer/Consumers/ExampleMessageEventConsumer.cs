using System;
using MassTransit.SharedBus;

namespace MassTransit.Consumer.Consumers;

public class ExampleMessageEventConsumer : IConsumer<ExampleMessageEvent>
{
    public Task Consume(ConsumeContext<ExampleMessageEvent> context)
    {
        Console.WriteLine($"Received message: {context.Message.Message}");
        return Task.CompletedTask;
    }
}
