using System;

namespace MassTransit.SharedBus.Models;

public record RequestMessage(int MessageId, string Message);