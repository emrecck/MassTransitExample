namespace MassTransit.SharedBus;

public interface ISharedBus
{
    Task Publish<T>(T message);
    Task Send<T>(T message);
}
