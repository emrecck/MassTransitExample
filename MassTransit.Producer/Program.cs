using MassTransit;
using MassTransit.Producer;
using MassTransit.SharedBus.Models;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();
builder.Services.AddMassTransit(x =>
{
    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("amqps://galurssz:OVn638Gdlev6jfZWeXAcW6SvlDW_SDyt@cougar.rmq.cloudamqp.com/galurssz");
    });
    x.AddRequestClient<RequestMessage>();
});

var host = builder.Build();
host.Run();
