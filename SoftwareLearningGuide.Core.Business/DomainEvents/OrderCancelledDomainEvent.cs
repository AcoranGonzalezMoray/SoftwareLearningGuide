namespace SoftwareLearningGuide.Core.Business.DomainEvents;




public sealed record OrderCancelledDomainEvent : IDomainEvent {
    public Guid EventId { get; init; } = Guid.NewGuid();
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;

    public required Guid OrderId { get; init; }
    public required string Reason { get; init; }
    public required DateTime CancelledAt { get; init; }
}
