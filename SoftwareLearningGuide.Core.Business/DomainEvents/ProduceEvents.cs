namespace SoftwareLearningGuide.Core.Business.DomainEvents;






public abstract class ProduceEvents {
    private readonly List<IDomainEvent> _domainEvents = [];




    public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();




    protected void AddDomainEvent(IDomainEvent domainEvent) {
        _domainEvents.Add(domainEvent);
    }




    public void RemoveDomainEvent(IDomainEvent domainEvent) {
        _domainEvents.Remove(domainEvent);
    }





    public void ClearDomainEvents() {
        _domainEvents.Clear();
    }
}
