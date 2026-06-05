using System;
using System.ComponentModel.DataAnnotations.Schema;
using TBP.Domain.Common;

namespace TBP.Domain.Entities;

public abstract class Entity
{
    public Guid Id { get; }
    private readonly List<DomainEvent> _domainEvents =[];
    [NotMapped]
    public IEnumerable<DomainEvent> DomainEvents=> _domainEvents.AsReadOnly();
    public Entity()
    {
        
    }
    public Entity(Guid id)
    {
        Id= id==Guid.Empty ? Guid.NewGuid():id;
    }
    public void AddDomainEvent(DomainEvent domainEvent)
    =>_domainEvents.Add(domainEvent);
    public void RemoveDomainEvent(DomainEvent domainEvent)
    =>_domainEvents.Remove(domainEvent);
    public void ClearDomainEvents()
    =>_domainEvents.Clear();
}