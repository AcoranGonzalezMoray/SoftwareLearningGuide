using MassTransit;
using SoftwareLearningGuide.Contracts.IntegrationEvents;

namespace SoftwareLearningGuide.Consumer.Consumers;












public sealed class OrderCreatedConsumer : IConsumer<OrderCreatedEvent> {
    private readonly ILogger<OrderCreatedConsumer> _logger;

    public OrderCreatedConsumer(ILogger<OrderCreatedConsumer> logger) {
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<OrderCreatedEvent> context) {
        var message = context.Message;

        _logger.LogWarning(
            "[OrderCreatedConsumer] Order created: OrderId={OrderId}, CustomerId={CustomerId}, Total={TotalAmount} {Currency}",
            message.OrderId,
            message.CustomerId,
            message.TotalAmount,
            message.Currency);

        await Task.CompletedTask;
    }
}
