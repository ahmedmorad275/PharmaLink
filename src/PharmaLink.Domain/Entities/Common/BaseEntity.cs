namespace PharmaLink.Domain.Entities.Common;

public abstract class BaseEntity
{
    public Guid Id { get; set; } = new Guid();
}
