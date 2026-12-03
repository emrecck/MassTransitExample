using System;

namespace MassTransit.SharedBus;

public class SharedBus(IBus bus) : ISharedBus
{
    public Task Publish<T>(T message)
    {
        return bus.Publish(message);
    }

    public Task Send<T>(T message)
    {
        return bus.Send(message);
    }
}
