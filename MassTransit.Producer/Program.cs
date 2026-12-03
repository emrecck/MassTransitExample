using MassTransit;
using MassTransit.Producer;
using MassTransit.SharedBus;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();
// builder.Services.AddSingleton<ISharedBus, SharedBus>();
builder.Services.AddMassTransit(x =>
{

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("amqps://galurssz:OVn638Gdlev6jfZWeXAcW6SvlDW_SDyt@cougar.rmq.cloudamqp.com/galurssz");
    });
});

// Send() needs a destination; map the message type to the consumer's queue.
EndpointConvention.Map<ExampleMessageEvent>(new Uri("queue:example-message-event-queue"));

var host = builder.Build();
host.Run();
