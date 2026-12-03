using MassTransit;
using MassTransit.Consumer;
using MassTransit.Consumer.Consumers;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();
builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<RequestResponsePatternMessageConsumer>();
    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("amqps://galurssz:OVn638Gdlev6jfZWeXAcW6SvlDW_SDyt@cougar.rmq.cloudamqp.com/galurssz");
        cfg.ReceiveEndpoint("request-queue", e =>
        {
            e.ConfigureConsumer<RequestResponsePatternMessageConsumer>(context);
        });
    });
});
var host = builder.Build();
host.Run();
