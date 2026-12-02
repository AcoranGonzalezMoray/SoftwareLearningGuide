using MassTransit;
using SoftwareLearningGuide.Contracts.IntegrationEvents;

namespace SoftwareLearningGuide.Consumer.Consumers;












public sealed class ProductCreatedConsumer : IConsumer<ProductCreatedEvent> {
    private readonly ILogger<ProductCreatedConsumer> _logger;

    public ProductCreatedConsumer(ILogger<ProductCreatedConsumer> logger) {
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<ProductCreatedEvent> context) {
        var message = context.Message;

        _logger.LogWarning(
            "[ProductCreatedConsumer] Product created: ProductId={ProductId}, Name={Name}, Price={Price}",
            message.ProductId,
            message.Name,
            message.Price);

        await Task.CompletedTask;
    }
}
