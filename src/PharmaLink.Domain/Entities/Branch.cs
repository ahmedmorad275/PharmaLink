using PharmaLink.Domain.Entities.Common;

namespace PharmaLink.Domain.Entities;

public class Branch : BaseEntity
{
    public string Name { get; set; } = default!;
    public string Address { get; set; } = default!;
    public bool IsActive { get; set; }

    public List<Batch> Batches { get; set; } = [];
    public List<Order> Orders { get; set; } = [];
}
