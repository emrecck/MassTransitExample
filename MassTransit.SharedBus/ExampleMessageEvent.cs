using System;

namespace MassTransit.SharedBus;

public class ExampleMessageEvent : IMessage
{
    public string Message { get; set; }
}
