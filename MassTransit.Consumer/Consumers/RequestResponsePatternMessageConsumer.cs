using System;
using MassTransit.SharedBus.Models;

namespace MassTransit.Consumer.Consumers;

public class RequestResponsePatternMessageConsumer : IConsumer<RequestMessage>
{
    public Task Consume(ConsumeContext<RequestMessage> context)
    {
        Console.WriteLine($"Received request message with ID: {context.Message.Message}");

        return context.RespondAsync(new ResponseMessage($"Received message with ID: {context.Message.MessageId}"));
    }
}
