using MassTransit;
using MassTransit.Consumer;
using MassTransit.Consumer.Consumers;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();
builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<ExampleMessageEventConsumer>();
    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("amqps://galurssz:OVn638Gdlev6jfZWeXAcW6SvlDW_SDyt@cougar.rmq.cloudamqp.com/galurssz");
        cfg.ReceiveEndpoint("example-message-event-queue", e =>
        {
            e.ConfigureConsumer<ExampleMessageEventConsumer>(context);
        });
    });
});
var host = builder.Build();
host.Run();
