namespace SoftwareLearningGuide.Core.Business.DomainEvents;





public sealed record ProductStockLowDomainEvent : IDomainEvent {
    public Guid EventId { get; init; } = Guid.NewGuid();
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;

    public required Guid ProductId { get; init; }
    public required int CurrentStock { get; init; }
}
