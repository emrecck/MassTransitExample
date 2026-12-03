using MassTransit.SharedBus.Models;
using MassTransit.SharedBus;

namespace MassTransit.Producer;

public class Worker(IServiceScopeFactory serviceScopeFactory) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        int counter = 0;
        while (!stoppingToken.IsCancellationRequested)
        {
            var scope = serviceScopeFactory.CreateAsyncScope();
            var client = scope.ServiceProvider.GetRequiredService<IRequestClient<RequestMessage>>();

            // var client = sharedBus.CreateRequestClient<RequestMessage>(new Uri("queue:request-queue"), TimeSpan.FromSeconds(30));

            var response = await client.GetResponse<ResponseMessage>(new RequestMessage(counter, $"Hello, World! {counter}"), cancellationToken: stoppingToken);

            Console.WriteLine($"Received response: {response.Message.Message}");

            counter++;
        }
    }
}
