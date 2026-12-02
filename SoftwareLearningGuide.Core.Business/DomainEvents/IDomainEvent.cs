using MediatR;

namespace SoftwareLearningGuide.Core.Business.DomainEvents;






public interface IDomainEvent : INotification {
    Guid EventId { get; }
    DateTime OccurredOn { get; }
}
