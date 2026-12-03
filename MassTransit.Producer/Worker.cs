using MassTransit.SharedBus;

namespace MassTransit.Producer;

public class Worker(IBus sharedBus) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        int counter = 0;
        while (!stoppingToken.IsCancellationRequested)
        {
            await sharedBus.Send<ExampleMessageEvent>(new
            {
                Message = $"Hello, World! {counter}"
            }, cancellationToken: stoppingToken);

            counter++;
            await Task.Delay(1000, stoppingToken); // Add a delay to avoid flooding the bus with messages
        }
    }
}
